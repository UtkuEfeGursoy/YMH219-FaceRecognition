using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// Yerel gönüllü örnek klasörleri (Dataset/<Etiket>/*.png) üzerinde
/// 8x8 uzamsal LBP/histogram tabanlı yüz tanıma ve güven skoru hesaplama servisi.
/// </summary>
public class FaceRecognizerService
{
    private const int FaceSize = 128;
    private const int GridSize = 4;
    private const int Bins = 16;

    private readonly List<(string Label, float[] Descriptor)> _samples = new();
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

                float[] desc = ComputeFaceDescriptor(img);
                _samples.Add((label, desc));
            }
        }

        return _samples.Count;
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

        float[] desc = ComputeFaceDescriptor(resized);
        _samples.Add((safeLabel, desc));
        return filePath;
    }

    public (string Label, double ConfidencePercent) Predict(Mat bgrFaceCrop)
    {
        if (_samples.Count == 0 || bgrFaceCrop.Empty())
        {
            return ("Eğitilmedi", 0.0);
        }

        float[] query = ComputeFaceDescriptor(bgrFaceCrop);

        var labelScores = new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (label, desc) in _samples)
        {
            double sim = CosineSimilarity(query, desc);
            if (!labelScores.TryGetValue(label, out var list))
            {
                list = new List<double>();
                labelScores[label] = list;
            }
            list.Add(sim);
        }

        string bestLabel = "Bilinmeyen";
        double bestScore = -1.0;

        foreach (var kvp in labelScores)
        {
            double maxSim = kvp.Value.Max();
            double avgTop = kvp.Value.OrderByDescending(x => x).Take(2).Average();
            double combined = (0.7 * maxSim) + (0.3 * avgTop);
            if (combined > bestScore)
            {
                bestScore = combined;
                bestLabel = kvp.Key;
            }
        }

        double confidence = Math.Clamp(bestScore * 100.0, 0.0, 99.9);
        if (confidence < 62.0)
        {
            return ("Bilinmeyen", confidence);
        }

        return (bestLabel, confidence);
    }

    private static float[] ComputeFaceDescriptor(Mat bgrFace)
    {
        using Mat gray = new();
        if (bgrFace.Channels() == 3)
            Cv2.CvtColor(bgrFace, gray, ColorConversionCodes.BGR2GRAY);
        else
            bgrFace.CopyTo(gray);

        using Mat normalized = new();
        Cv2.Resize(gray, normalized, new OpenCvSharp.Size(FaceSize, FaceSize));
        Cv2.EqualizeHist(normalized, normalized);

        // 3x3 Local Binary Pattern kodu + 4x4 uzamsal histogram (LBPH yaklaşımı)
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

        float[] descriptor = new float[GridSize * GridSize * Bins];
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
                        descriptor[offset + bin] += 1f;
                        cellSum += 1f;
                    }
                }

                if (cellSum > 0)
                {
                    for (int b = 0; b < Bins; b++)
                    {
                        descriptor[offset + b] /= cellSum;
                    }
                }

                offset += Bins;
            }
        }

        return descriptor;
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        double dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        double denom = Math.Sqrt(normA) * Math.Sqrt(normB);
        return denom > 1e-9 ? dot / denom : 0.0;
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
