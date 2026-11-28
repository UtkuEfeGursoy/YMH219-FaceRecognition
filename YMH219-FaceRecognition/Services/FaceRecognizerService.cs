#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// Yerel gönüllü örnek klasörleri (Dataset/<Etiket>/*.png) üzerinde
/// normalize görünüm şablonu (Pearson r) + 8x8 uzamsal LBP histogramı (Ki-kare benzerliği) ile
/// yüz tanıma, katı yabancı reddi ("Tanınmayan Kişi") ve veri seti sıfırlama servisi.
/// </summary>
public class FaceRecognizerService
{
    private const int FaceSize = 128;
    private const int TemplateSize = 32;
    private const int GridSize = 8;
    private const int Bins = 16;

    private readonly List<(string Label, float[] Template, float[] LbpHist)> _samples = new();
    public string DatasetRoot { get; }

    public int SampleCount => _samples.Count;
    public IReadOnlyDictionary<string, int> LabelCounts =>
        _samples.GroupBy(s => s.Label, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

    public FaceRecognizerService(string? datasetRoot = null)
    {
        DatasetRoot = datasetRoot ?? Path.Combine(AppContext.BaseDirectory, "Dataset");
        Directory.CreateDirectory(DatasetRoot);
    }

    public int TrainFromDirectory()
    {
        _samples.Clear();
        if (!Directory.Exists(DatasetRoot))
        {
            return 0;
        }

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

                var (template, lbpHist) = ComputeFeatures(img);
                _samples.Add((label, template, lbpHist));
            }
        }

        return _samples.Count;
    }

    public void ResetDataset()
    {
        _samples.Clear();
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
        Cv2.Resize(bgrFaceCrop, resized, new OpenCvSharp.Size(FaceSize, FaceSize));

        string filePath = Path.Combine(labelDir, $"sample_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
        Cv2.ImWrite(filePath, resized);

        var (template, lbpHist) = ComputeFeatures(resized);
        _samples.Add((safeLabel, template, lbpHist));
        return filePath;
    }

    public (string Label, double ConfidencePercent) Predict(Mat bgrFaceCrop)
    {
        if (_samples.Count == 0 || bgrFaceCrop.Empty())
        {
            return ("Tanınmayan Kişi", 0.0);
        }

        var (qTemplate, qLbp) = ComputeFeatures(bgrFaceCrop);

        string bestLabel = "Tanınmayan Kişi";
        double bestCombined = -1.0;
        double bestTemplateR = -1.0;

        foreach (var group in _samples.GroupBy(s => s.Label, StringComparer.OrdinalIgnoreCase))
        {
            double maxTemplate = double.MinValue;
            double maxLbpSim = double.MinValue;
            double maxCombined = double.MinValue;

            foreach (var sample in group)
            {
                double r = DotProduct(qTemplate, sample.Template);
                double lbpSim = ChiSquareSimilarity(qLbp, sample.LbpHist);
                double combined = (0.60 * Math.Max(0.0, r)) + (0.40 * lbpSim);
                if (combined > maxCombined)
                {
                    maxCombined = combined;
                    maxTemplate = r;
                    maxLbpSim = lbpSim;
                }
            }

            if (maxCombined > bestCombined)
            {
                bestCombined = maxCombined;
                bestTemplateR = maxTemplate;
                bestLabel = group.Key;
            }
        }

        double confidence = Math.Clamp(bestCombined * 100.0, 0.0, 99.9);
        if (bestTemplateR < 0.62 || confidence < 74.0)
        {
            return ("Tanınmayan Kişi", confidence);
        }

        return (bestLabel, confidence);
    }

    private static (float[] Template, float[] LbpHist) ComputeFeatures(Mat bgrFace)
    {
        using Mat gray = new();
        if (bgrFace.Channels() == 3)
            Cv2.CvtColor(bgrFace, gray, ColorConversionCodes.BGR2GRAY);
        else
            bgrFace.CopyTo(gray);

        // Yüz çevresindeki saç/arka plan etkisini azaltmak için %10 iç kırpma
        int padX = Math.Max(1, (int)(gray.Width * 0.10));
        int padY = Math.Max(1, (int)(gray.Height * 0.10));
        Rect inner = gray.Width > 20 && gray.Height > 20
            ? new Rect(padX, padY, gray.Width - 2 * padX, gray.Height - 2 * padY)
            : new Rect(0, 0, gray.Width, gray.Height);
        using Mat cropped = new(gray, inner);

        using Mat normalized = new();
        Cv2.Resize(cropped, normalized, new OpenCvSharp.Size(FaceSize, FaceSize));
        Cv2.EqualizeHist(normalized, normalized);

        // 1) Z-normalize edilmiş 32x32 görünüm şablonu (Pearson r için birim vektör)
        using Mat small = new();
        Cv2.Resize(normalized, small, new OpenCvSharp.Size(TemplateSize, TemplateSize));
        float[] template = new float[TemplateSize * TemplateSize];
        double sum = 0;
        for (int y = 0; y < TemplateSize; y++)
        {
            for (int x = 0; x < TemplateSize; x++)
            {
                float v = small.At<byte>(y, x);
                template[y * TemplateSize + x] = v;
                sum += v;
            }
        }
        float mean = (float)(sum / template.Length);
        double normSq = 0;
        for (int i = 0; i < template.Length; i++)
        {
            template[i] -= mean;
            normSq += template[i] * template[i];
        }
        float invNorm = normSq > 1e-6 ? (float)(1.0 / Math.Sqrt(normSq)) : 0f;
        for (int i = 0; i < template.Length; i++) template[i] *= invNorm;

        // 2) 3x3 LBP kodu + 8x8 uzamsal histogram
        byte[,] lbp = new byte[FaceSize, FaceSize];
        for (int y = 1; y < FaceSize - 1; y++)
        {
            for (int x = 1; x < FaceSize - 1; x++)
            {
                byte c = normalized.At<byte>(y, x);
                byte code = 0;
                if (normalized.At<byte>(y - 1, x - 1) >= c) code |= 1 << 7;
                if (normalized.At<byte>(y - 1, x) >= c) code |= 1 << 6;
                if (normalized.At<byte>(y - 1, x + 1) >= c) code |= 1 << 5;
                if (normalized.At<byte>(y, x + 1) >= c) code |= 1 << 4;
                if (normalized.At<byte>(y + 1, x + 1) >= c) code |= 1 << 3;
                if (normalized.At<byte>(y + 1, x) >= c) code |= 1 << 2;
                if (normalized.At<byte>(y + 1, x - 1) >= c) code |= 1 << 1;
                if (normalized.At<byte>(y, x - 1) >= c) code |= 1 << 0;
                lbp[y, x] = code;
            }
        }

        float[] lbpHist = new float[GridSize * GridSize * Bins];
        int cellSize = FaceSize / GridSize;
        int offset = 0;

        for (int gy = 0; gy < GridSize; gy++)
        {
            for (int gx = 0; gx < GridSize; gx++)
            {
                int startY = gy * cellSize;
                int startX = gx * cellSize;
                float cellSum = 0;

                for (int y = startY; y < startY + cellSize; y++)
                {
                    for (int x = startX; x < startX + cellSize; x++)
                    {
                        int bin = lbp[y, x] * Bins / 256;
                        lbpHist[offset + bin] += 1f;
                        cellSum += 1f;
                    }
                }

                if (cellSum > 0)
                {
                    for (int b = 0; b < Bins; b++) lbpHist[offset + b] /= cellSum;
                }
                offset += Bins;
            }
        }

        return (template, lbpHist);
    }

    private static double DotProduct(float[] a, float[] b)
    {
        double dot = 0;
        for (int i = 0; i < a.Length; i++) dot += a[i] * b[i];
        return dot;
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
        double normChi = chiSq / (GridSize * GridSize);
        return Math.Exp(-1.2 * normChi);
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
