#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// Saf C# dizi işleme tabanlı, çok ölçekli (%90 / %100 / %110) ve yoğun kaymaya dayanıklı
/// iç yüz ovali şablonu + 4 yatay bant tutarlılığı + 8x8 uzamsal LBP Ki-kare +
/// 4x4 çakışmalı HOG vektörü ile yüz tanıma, yatay ayna artırımı ve yabancı reddi servisi.
/// </summary>
public class FaceRecognizerService
{
    private const int FaceSize = 128;
    private const int GridW = 34;
    private const int GridH = 36;
    private const int InnerW = 22;
    private const int InnerH = 28;
    private const int InnerLen = InnerW * InnerH; // 616
    private const int InnerColStart = 4;
    private const int InnerRowStart = 2;
    private const int BandCount = 4;
    private const int BandRows = InnerH / BandCount; // 7
    private const int BandLen = BandRows * InnerW; // 154

    private const int LbpGrid = 8;
    private const int LbpBins = 16;
    private const int HogBlocks = 4;
    private const int HogBins = 8;
    private const int HogBlockSize = 48;
    private const int HogStride = 26;

    private static readonly int[] DenseOffsets = { 0, 1, 2, 3, 4 };
    private static readonly int[] ScaleOffsets = { 1, 2, 3 };

    private sealed record GalleryEntry(
        string Label,
        bool IsMirrored,
        float[] CenterPatch,
        float[] LbpHist,
        float[] HogVec);

    private readonly object _sync = new();
    private readonly List<GalleryEntry> _samples = new();
    public string DatasetRoot { get; }

    public int SampleCount
    {
        get
        {
            lock (_sync)
            {
                return _samples.Count(s => !s.IsMirrored);
            }
        }
    }

    public IReadOnlyDictionary<string, int> LabelCounts
    {
        get
        {
            lock (_sync)
            {
                return _samples
                    .Where(s => !s.IsMirrored)
                    .GroupBy(s => s.Label, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            }
        }
    }

    public FaceRecognizerService(string? datasetRoot = null)
    {
        DatasetRoot = datasetRoot ?? Path.Combine(AppContext.BaseDirectory, "Dataset");
        Directory.CreateDirectory(DatasetRoot);
    }

    public int TrainFromDirectory()
    {
        List<GalleryEntry> loaded = new();
        if (Directory.Exists(DatasetRoot))
        {
            foreach (string labelDir in Directory.GetDirectories(DatasetRoot))
            {
                string label = Path.GetFileName(labelDir);
                if (string.IsNullOrWhiteSpace(label)) continue;

                string[] files = Directory.GetFiles(labelDir, "*.*")
                    .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                foreach (string file in files)
                {
                    using Mat img = Cv2.ImRead(file, ImreadModes.Color);
                    if (img.Empty()) continue;

                    AddSampleWithMirrorToList(loaded, label, img);
                }
            }
        }

        lock (_sync)
        {
            _samples.Clear();
            _samples.AddRange(loaded);
            return _samples.Count(s => !s.IsMirrored);
        }
    }

    public void ResetDataset()
    {
        lock (_sync)
        {
            _samples.Clear();
        }

        if (Directory.Exists(DatasetRoot))
        {
            foreach (string dir in Directory.GetDirectories(DatasetRoot))
            {
                Directory.Delete(dir, recursive: true);
            }
        }
        Directory.CreateDirectory(DatasetRoot);
    }

    public string AddSample(Mat bgrFaceCrop, string label)
    {
        if (bgrFaceCrop.Empty())
        {
            throw new ArgumentException("Kaydedilecek yüz görüntüsü boş.", nameof(bgrFaceCrop));
        }

        string safeLabel = SanitizeLabel(label);
        if (string.IsNullOrWhiteSpace(safeLabel))
        {
            throw new ArgumentException("Geçerli bir kişi etiketi girin.", nameof(label));
        }

        string labelDir = Path.Combine(DatasetRoot, safeLabel);
        Directory.CreateDirectory(labelDir);

        using Mat resized = new();
        Cv2.Resize(bgrFaceCrop, resized, new OpenCvSharp.Size(FaceSize, FaceSize), 0, 0, InterpolationFlags.Linear);

        string filePath = Path.Combine(labelDir, $"sample_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
        Cv2.ImWrite(filePath, resized);

        List<GalleryEntry> pair = new(2);
        AddSampleWithMirrorToList(pair, safeLabel, resized);

        lock (_sync)
        {
            _samples.AddRange(pair);
        }

        return filePath;
    }

    public (string Label, double ConfidencePercent) Predict(Mat bgrFaceCrop)
    {
        GalleryEntry[] snapshot;
        lock (_sync)
        {
            if (_samples.Count == 0 || bgrFaceCrop.Empty())
            {
                return ("Tanınmayan Kişi", 0.0);
            }
            snapshot = _samples.ToArray();
        }

        var (qPatches, qLbp, qHog) = ExtractQueryFeatures(bgrFaceCrop);

        string bestLabel = "Tanınmayan Kişi";
        double bestClassScore = -1.0;
        double bestMaxR = -1.0;
        double bestMinBandR = -1.0;

        foreach (var group in snapshot.GroupBy(s => s.Label, StringComparer.OrdinalIgnoreCase))
        {
            double top1Combined = -1.0;
            double top2Combined = -1.0;
            double top1MaxR = 0.0;
            double top1MinBandR = 0.0;
            int count = 0;

            foreach (GalleryEntry sample in group)
            {
                count++;
                double maxR = double.MinValue;
                int bestPatchIdx = 0;
                for (int s = 0; s < qPatches.Length; s++)
                {
                    double r = DotProduct(qPatches[s], sample.CenterPatch);
                    if (r > maxR)
                    {
                        maxR = r;
                        bestPatchIdx = s;
                    }
                }

                double minBandR = MinBandCorrelation(qPatches[bestPatchIdx], sample.CenterPatch);
                double lbpSim = ChiSquareSimilarity(qLbp, sample.LbpHist);
                double hogDot = Math.Clamp(DotProduct(qHog, sample.HogVec), 0.0, 1.0);
                double hogSim = Math.Exp(-1.4 * Math.Max(0.0, 2.0 * (1.0 - hogDot)));

                double effR = (0.70 * Math.Max(0.0, maxR)) + (0.30 * Math.Max(0.0, minBandR));
                double combined = (0.72 * effR) + (0.14 * lbpSim) + (0.14 * hogSim);

                if (combined > top1Combined)
                {
                    top2Combined = top1Combined;
                    top1Combined = combined;
                    top1MaxR = maxR;
                    top1MinBandR = minBandR;
                }
                else if (combined > top2Combined)
                {
                    top2Combined = combined;
                }
            }

            double classScore = count >= 3 && top2Combined > 0.0
                ? (0.80 * top1Combined) + (0.20 * top2Combined)
                : top1Combined;

            if (classScore > bestClassScore)
            {
                bestClassScore = classScore;
                bestMaxR = top1MaxR;
                bestMinBandR = top1MinBandR;
                bestLabel = group.Key;
            }
        }

        double confidence = Math.Clamp(bestClassScore * 100.0, 0.0, 99.9);
        if (bestMaxR < 0.920 || bestMinBandR < 0.875 || confidence < 88.5)
        {
            return ("Tanınmayan Kişi", confidence);
        }

        return (bestLabel, confidence);
    }

    private static void AddSampleWithMirrorToList(List<GalleryEntry> target, string label, Mat faceMat)
    {
        var (origPatch, origLbp, origHog) = ExtractGalleryFeatures(faceMat);
        target.Add(new GalleryEntry(label, false, origPatch, origLbp, origHog));

        using Mat flipped = new();
        Cv2.Flip(faceMat, flipped, FlipMode.Y);
        var (flipPatch, flipLbp, flipHog) = ExtractGalleryFeatures(flipped);
        target.Add(new GalleryEntry(label, true, flipPatch, flipLbp, flipHog));
    }

    private static (float[] CenterPatch, float[] LbpHist, float[] HogVec) ExtractGalleryFeatures(Mat bgrFace)
    {
        using Mat gray = ToGray(bgrFace);
        byte[] norm128 = BuildNormalized128(gray);
        byte[] grid100 = BuildPatchGrid34x36(gray);

        float[] centerPatch = ExtractZNormalizedInnerOval(grid100, 2, 2);
        float[] lbpHist = ComputeLbpHistogram(norm128);
        float[] hogVec = ComputeOverlappingHog(norm128);
        return (centerPatch, lbpHist, hogVec);
    }

    private static (float[][] Patches, float[] LbpHist, float[] HogVec) ExtractQueryFeatures(Mat bgrFace)
    {
        using Mat gray = ToGray(bgrFace);
        byte[] norm128 = BuildNormalized128(gray);

        float[][] patches = new float[25 + 9 + 9][];
        int pIdx = 0;

        // Ölçek 1.00x: yoğun 5x5 kayma araması
        byte[] grid100 = BuildPatchGrid34x36(gray);
        foreach (int oy in DenseOffsets)
        {
            foreach (int ox in DenseOffsets)
            {
                patches[pIdx++] = ExtractZNormalizedInnerOval(grid100, ox, oy);
            }
        }

        // Ölçek 0.90x (%90 merkez kırpma)
        int cW = Math.Max(4, (int)Math.Round(gray.Width * 0.90));
        int cH = Math.Max(4, (int)Math.Round(gray.Height * 0.90));
        int cX = Math.Max(0, (gray.Width - cW) / 2);
        int cY = Math.Max(0, (gray.Height - cH) / 2);
        using (Mat zoomIn = new(gray, new Rect(cX, cY, Math.Min(cW, gray.Width - cX), Math.Min(cH, gray.Height - cY))))
        {
            byte[] grid090 = BuildPatchGrid34x36(zoomIn);
            foreach (int oy in ScaleOffsets)
            {
                foreach (int ox in ScaleOffsets)
                {
                    patches[pIdx++] = ExtractZNormalizedInnerOval(grid090, ox, oy);
                }
            }
        }

        // Ölçek 1.10x (%5 kenar dolgulu)
        int padX = Math.Max(1, (int)Math.Round(gray.Width * 0.05));
        int padY = Math.Max(1, (int)Math.Round(gray.Height * 0.05));
        using (Mat zoomOut = new())
        {
            Cv2.CopyMakeBorder(gray, zoomOut, padY, padY, padX, padX, BorderTypes.Replicate);
            byte[] grid110 = BuildPatchGrid34x36(zoomOut);
            foreach (int oy in ScaleOffsets)
            {
                foreach (int ox in ScaleOffsets)
                {
                    patches[pIdx++] = ExtractZNormalizedInnerOval(grid110, ox, oy);
                }
            }
        }

        float[] lbpHist = ComputeLbpHistogram(norm128);
        float[] hogVec = ComputeOverlappingHog(norm128);
        return (patches, lbpHist, hogVec);
    }

    private static Mat ToGray(Mat bgrFace)
    {
        Mat gray = new();
        if (bgrFace.Channels() >= 3)
            Cv2.CvtColor(bgrFace, gray, ColorConversionCodes.BGR2GRAY);
        else
            bgrFace.CopyTo(gray);
        return gray;
    }

    private static byte[] BuildNormalized128(Mat gray)
    {
        int padX = Math.Max(1, (int)(gray.Width * 0.08));
        int padY = Math.Max(1, (int)(gray.Height * 0.06));
        Rect inner = gray.Width > 24 && gray.Height > 24
            ? new Rect(padX, padY, gray.Width - (2 * padX), gray.Height - (2 * padY))
            : new Rect(0, 0, gray.Width, gray.Height);

        using Mat cropped = new(gray, inner);
        using Mat normalized = new();
        Cv2.Resize(cropped, normalized, new OpenCvSharp.Size(FaceSize, FaceSize), 0, 0, InterpolationFlags.Linear);
        Cv2.EqualizeHist(normalized, normalized);
        normalized.GetArray(out byte[] bytes);
        return bytes;
    }

    private static byte[] BuildPatchGrid34x36(Mat gray)
    {
        using Mat blurred = new();
        Cv2.GaussianBlur(gray, blurred, new OpenCvSharp.Size(5, 5), 1.0);
        using Mat resized = new();
        Cv2.Resize(blurred, resized, new OpenCvSharp.Size(GridW, GridH), 0, 0, InterpolationFlags.Area);
        resized.GetArray(out byte[] bytes);
        return bytes;
    }

    private static float[] ExtractZNormalizedInnerOval(byte[] grid, int offsetX, int offsetY)
    {
        float[] patch = new float[InnerLen];
        double sum = 0;
        int dst = 0;

        for (int y = 0; y < InnerH; y++)
        {
            int srcRow = (offsetY + InnerRowStart + y) * GridW + offsetX + InnerColStart;
            for (int x = 0; x < InnerW; x++)
            {
                float v = grid[srcRow + x];
                patch[dst++] = v;
                sum += v;
            }
        }

        float mean = (float)(sum / InnerLen);
        double normSq = 0;
        for (int i = 0; i < InnerLen; i++)
        {
            float d = patch[i] - mean;
            patch[i] = d;
            normSq += d * d;
        }

        float invNorm = normSq > 1e-6 ? (float)(1.0 / Math.Sqrt(normSq)) : 0f;
        for (int i = 0; i < InnerLen; i++)
        {
            patch[i] *= invNorm;
        }

        return patch;
    }

    private static double MinBandCorrelation(float[] a, float[] b)
    {
        double minR = double.MaxValue;
        for (int band = 0; band < BandCount; band++)
        {
            int start = band * BandLen;
            int end = start + BandLen;

            double meanA = 0;
            double meanB = 0;
            for (int i = start; i < end; i++)
            {
                meanA += a[i];
                meanB += b[i];
            }
            meanA /= BandLen;
            meanB /= BandLen;

            double num = 0;
            double varA = 0;
            double varB = 0;
            for (int i = start; i < end; i++)
            {
                double da = a[i] - meanA;
                double db = b[i] - meanB;
                num += da * db;
                varA += da * da;
                varB += db * db;
            }

            double denom = Math.Sqrt(varA * varB);
            double r = denom > 1e-7 ? num / denom : 0.0;
            if (r < minR) minR = r;
        }
        return minR;
    }

    private static float[] ComputeLbpHistogram(byte[] norm128)
    {
        float[] hist = new float[LbpGrid * LbpGrid * LbpBins];
        int cellSize = FaceSize / LbpGrid; // 16

        for (int y = 1; y < FaceSize - 1; y++)
        {
            int gy = y / cellSize;
            int row = y * FaceSize;
            int rowPrev = row - FaceSize;
            int rowNext = row + FaceSize;

            for (int x = 1; x < FaceSize - 1; x++)
            {
                byte c = norm128[row + x];
                int code = 0;
                if (norm128[rowPrev + x - 1] >= c) code |= 128;
                if (norm128[rowPrev + x] >= c) code |= 64;
                if (norm128[rowPrev + x + 1] >= c) code |= 32;
                if (norm128[row + x + 1] >= c) code |= 16;
                if (norm128[rowNext + x + 1] >= c) code |= 8;
                if (norm128[rowNext + x] >= c) code |= 4;
                if (norm128[rowNext + x - 1] >= c) code |= 2;
                if (norm128[row + x - 1] >= c) code |= 1;

                int gx = x / cellSize;
                int offset = (gy * LbpGrid + gx) * LbpBins;
                hist[offset + (code >> 4)] += 1f;
            }
        }

        for (int cell = 0; cell < LbpGrid * LbpGrid; cell++)
        {
            int offset = cell * LbpBins;
            float sum = 0f;
            for (int b = 0; b < LbpBins; b++) sum += hist[offset + b];
            if (sum > 0f)
            {
                float inv = 1f / sum;
                for (int b = 0; b < LbpBins; b++) hist[offset + b] *= inv;
            }
        }

        return hist;
    }

    private static float[] ComputeOverlappingHog(byte[] norm128)
    {
        float[] hog = new float[HogBlocks * HogBlocks * HogBins];
        const float InvPi = 1f / MathF.PI;

        int blockIdx = 0;
        for (int by = 0; by < HogBlocks; by++)
        {
            int yStart = Math.Max(1, by * HogStride);
            int yEnd = Math.Min(FaceSize - 1, (by * HogStride) + HogBlockSize);

            for (int bx = 0; bx < HogBlocks; bx++)
            {
                int xStart = Math.Max(1, bx * HogStride);
                int xEnd = Math.Min(FaceSize - 1, (bx * HogStride) + HogBlockSize);
                int offset = blockIdx * HogBins;

                for (int y = yStart; y < yEnd; y++)
                {
                    int row = y * FaceSize;
                    int rowPrev = row - FaceSize;
                    int rowNext = row + FaceSize;

                    for (int x = xStart; x < xEnd; x++)
                    {
                        float gx = norm128[row + x + 1] - norm128[row + x - 1];
                        float gy = norm128[rowNext + x] - norm128[rowPrev + x];
                        float mag = MathF.Sqrt((gx * gx) + (gy * gy));
                        if (mag < 1e-4f) continue;

                        float angle = MathF.Atan2(gy, gx);
                        if (angle < 0f) angle += MathF.PI;
                        int bin = Math.Clamp((int)(angle * InvPi * HogBins), 0, HogBins - 1);
                        hog[offset + bin] += mag;
                    }
                }

                blockIdx++;
            }
        }

        double normSq = 0;
        for (int i = 0; i < hog.Length; i++) normSq += hog[i] * hog[i];
        float invNorm = normSq > 1e-6 ? (float)(1.0 / Math.Sqrt(normSq)) : 0f;
        for (int i = 0; i < hog.Length; i++) hog[i] *= invNorm;

        return hog;
    }

    private static double ChiSquareSimilarity(float[] a, float[] b)
    {
        double chiSq = 0;
        for (int i = 0; i < a.Length; i++)
        {
            double s = a[i] + b[i];
            if (s > 1e-7)
            {
                double diff = a[i] - b[i];
                chiSq += (diff * diff) / s;
            }
        }
        double normChi = chiSq / (LbpGrid * LbpGrid);
        return Math.Exp(-1.5 * normChi);
    }

    private static double DotProduct(float[] a, float[] b)
    {
        double dot = 0;
        for (int i = 0; i < a.Length; i++) dot += a[i] * b[i];
        return dot;
    }

    private static string SanitizeLabel(string label)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            label = label.Replace(c, '_');
        }
        return label.Trim();
    }
}
