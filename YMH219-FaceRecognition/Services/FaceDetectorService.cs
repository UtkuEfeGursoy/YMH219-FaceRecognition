#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// İş parçacığı güvenli CLAHE aydınlatma normalizasyonu, adaptif ölçekleme ve
/// IoU tabanlı tekrar bastırma (NMS) ile çoklu yüz tespiti yapan servis sınıfı.
/// </summary>
public class FaceDetectorService : IDisposable
{
    private const int MaxDetectionDimension = 720;
    private readonly object _sync = new();
    private readonly CascadeClassifier _cascade;
    private readonly CLAHE _clahe;

    public string ModelPath { get; }
    public bool IsModelLoaded { get; }

    public FaceDetectorService(string? modelPath = null)
    {
        ModelPath = modelPath ?? Path.Combine(AppContext.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");
        if (!File.Exists(ModelPath))
        {
            throw new FileNotFoundException(
                $"Yüz algılama model dosyası bulunamadı: '{ModelPath}'. " +
                "Lütfen Models/haarcascade_frontalface_default.xml dosyasının mevcut olduğundan emin olun.",
                ModelPath);
        }

        _cascade = new CascadeClassifier(ModelPath);
        if (_cascade.Empty())
        {
            throw new InvalidOperationException($"Haar Cascade modeli yüklenemedi: '{ModelPath}'.");
        }

        _clahe = Cv2.CreateCLAHE(clipLimit: 2.0, tileGridSize: new OpenCvSharp.Size(8, 8));
        IsModelLoaded = true;
    }

    public Rect[] DetectFaces(Mat bgrFrame)
    {
        if (bgrFrame.Empty())
        {
            return Array.Empty<Rect>();
        }

        lock (_sync)
        {
            using Mat gray = new();
            if (bgrFrame.Channels() >= 3)
                Cv2.CvtColor(bgrFrame, gray, ColorConversionCodes.BGR2GRAY);
            else
                bgrFrame.CopyTo(gray);

            int maxDim = Math.Max(gray.Width, gray.Height);
            double scale = maxDim > MaxDetectionDimension ? (double)MaxDetectionDimension / maxDim : 1.0;

            using Mat work = new();
            if (scale < 0.999)
            {
                int sw = Math.Max(1, (int)Math.Round(gray.Width * scale));
                int sh = Math.Max(1, (int)Math.Round(gray.Height * scale));
                Cv2.Resize(gray, work, new OpenCvSharp.Size(sw, sh), 0, 0, InterpolationFlags.Area);
            }
            else
            {
                gray.CopyTo(work);
            }

            _clahe.Apply(work, work);

            int minSide = scale < 0.999
                ? Math.Max(44, Math.Min(work.Width, work.Height) / 11)
                : 48;

            Rect[] raw = _cascade.DetectMultiScale(
                image: work,
                scaleFactor: 1.10,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new OpenCvSharp.Size(minSide, minSide));

            if (raw.Length == 0)
            {
                return Array.Empty<Rect>();
            }

            double invScale = 1.0 / scale;
            List<Rect> mapped = new(raw.Length);
            foreach (Rect r in raw)
            {
                int x = Math.Max(0, (int)Math.Round(r.X * invScale));
                int y = Math.Max(0, (int)Math.Round(r.Y * invScale));
                int w = Math.Min(bgrFrame.Width - x, Math.Max(1, (int)Math.Round(r.Width * invScale)));
                int h = Math.Min(bgrFrame.Height - y, Math.Max(1, (int)Math.Round(r.Height * invScale)));
                mapped.Add(new Rect(x, y, w, h));
            }

            return ApplyNonMaxSuppression(mapped)
                .OrderBy(r => r.X)
                .ThenBy(r => r.Y)
                .ToArray();
        }
    }

    private static List<Rect> ApplyNonMaxSuppression(List<Rect> candidates)
    {
        if (candidates.Count <= 1) return candidates;

        List<Rect> sorted = candidates
            .OrderByDescending(r => r.Width * r.Height)
            .ToList();
        List<Rect> kept = new(sorted.Count);

        foreach (Rect candidate in sorted)
        {
            bool suppress = false;
            int candArea = Math.Max(1, candidate.Width * candidate.Height);

            foreach (Rect existing in kept)
            {
                int ix1 = Math.Max(candidate.X, existing.X);
                int iy1 = Math.Max(candidate.Y, existing.Y);
                int ix2 = Math.Min(candidate.Right, existing.Right);
                int iy2 = Math.Min(candidate.Bottom, existing.Bottom);

                int iw = Math.Max(0, ix2 - ix1);
                int ih = Math.Max(0, iy2 - iy1);
                int inter = iw * ih;
                if (inter == 0) continue;

                int exArea = Math.Max(1, existing.Width * existing.Height);
                int union = candArea + exArea - inter;
                double iou = (double)inter / Math.Max(1, union);
                double smallerOverlap = (double)inter / Math.Min(candArea, exArea);

                if (iou > 0.40 || smallerOverlap > 0.75)
                {
                    suppress = true;
                    break;
                }
            }

            if (!suppress)
            {
                kept.Add(candidate);
            }
        }

        return kept;
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _clahe.Dispose();
            _cascade.Dispose();
        }
    }
}
