#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using OpenCvSharp;
using YMH219_FaceRecognition.Models;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// Canlı kamera kareleri arasında yüz kutularını üstel hareketli ortalama (EMA) ile yumuşatan
/// ve kimlik etiketlerini çoğunluk oylamasıyla (histerezis) titreşimsiz sabitleyen servis.
/// </summary>
public class FaceTrackerService
{
    private const double BoxAlpha = 0.50;
    private const double ConfAlpha = 0.40;
    private const int VoteWindow = 5;
    private const int MaxMissedFrames = 2;

    private sealed class FaceTrack
    {
        public int TrackId { get; init; }
        public double X { get; set; }
        public double Y { get; set; }
        public double W { get; set; }
        public double H { get; set; }
        public Queue<string> RecentLabels { get; } = new();
        public string StableLabel { get; set; } = "Tanınmayan Kişi";
        public double SmoothConfidence { get; set; }
        public int MissedFrames { get; set; }

        public Rect ToClampedRect(int frameWidth, int frameHeight)
        {
            int rx = Math.Clamp((int)Math.Round(X), 0, Math.Max(0, frameWidth - 1));
            int ry = Math.Clamp((int)Math.Round(Y), 0, Math.Max(0, frameHeight - 1));
            int rw = Math.Clamp((int)Math.Round(W), 1, Math.Max(1, frameWidth - rx));
            int rh = Math.Clamp((int)Math.Round(H), 1, Math.Max(1, frameHeight - ry));
            return new Rect(rx, ry, rw, rh);
        }
    }

    private readonly object _sync = new();
    private readonly List<FaceTrack> _tracks = new();
    private int _nextTrackId = 1;

    public void Reset()
    {
        lock (_sync)
        {
            _tracks.Clear();
            _nextTrackId = 1;
        }
    }

    public List<DetectedFace> Update(
        Rect[] detectedRects,
        Func<Rect, (string Label, double Confidence)> predictor,
        int frameWidth,
        int frameHeight,
        bool isStaticImage)
    {
        if (isStaticImage)
        {
            Reset();
            List<DetectedFace> staticResults = new(detectedRects.Length);
            for (int i = 0; i < detectedRects.Length; i++)
            {
                Rect clamped = ClampRect(detectedRects[i], frameWidth, frameHeight);
                var (label, confidence) = predictor(clamped);
                staticResults.Add(new DetectedFace
                {
                    TrackId = i + 1,
                    BoundingBox = clamped,
                    PredictedLabel = label,
                    Confidence = confidence,
                    Timestamp = DateTime.Now
                });
            }
            return staticResults;
        }

        lock (_sync)
        {
            HashSet<int> matchedTrackIds = new();
            HashSet<int> matchedDetIndices = new();

            var pairs = new List<(FaceTrack Track, int DetIdx, double Score)>();
            foreach (FaceTrack track in _tracks)
            {
                Rect tr = track.ToClampedRect(frameWidth, frameHeight);
                for (int di = 0; di < detectedRects.Length; di++)
                {
                    Rect dr = detectedRects[di];
                    double iou = ComputeIoU(tr, dr);
                    double distRatio = CenterDistanceRatio(tr, dr);

                    if (iou >= 0.20 || distRatio <= 0.55)
                    {
                        double score = (2.0 * iou) + Math.Max(0.0, 1.0 - distRatio);
                        pairs.Add((track, di, score));
                    }
                }
            }

            foreach (var pair in pairs.OrderByDescending(p => p.Score))
            {
                if (matchedTrackIds.Contains(pair.Track.TrackId) || matchedDetIndices.Contains(pair.DetIdx))
                {
                    continue;
                }

                matchedTrackIds.Add(pair.Track.TrackId);
                matchedDetIndices.Add(pair.DetIdx);

                FaceTrack track = pair.Track;
                Rect det = ClampRect(detectedRects[pair.DetIdx], frameWidth, frameHeight);

                track.X = (BoxAlpha * det.X) + ((1.0 - BoxAlpha) * track.X);
                track.Y = (BoxAlpha * det.Y) + ((1.0 - BoxAlpha) * track.Y);
                track.W = (BoxAlpha * det.Width) + ((1.0 - BoxAlpha) * track.W);
                track.H = (BoxAlpha * det.Height) + ((1.0 - BoxAlpha) * track.H);
                track.MissedFrames = 0;

                Rect smoothed = track.ToClampedRect(frameWidth, frameHeight);
                var (rawLabel, rawConf) = predictor(smoothed);
                string prevLabel = track.StableLabel;

                track.RecentLabels.Enqueue(rawLabel);
                while (track.RecentLabels.Count > VoteWindow) track.RecentLabels.Dequeue();

                string majority = ResolveMajorityLabel(track.RecentLabels, rawLabel);
                track.StableLabel = majority;
                track.SmoothConfidence = string.Equals(prevLabel, majority, StringComparison.OrdinalIgnoreCase)
                    ? (ConfAlpha * rawConf) + ((1.0 - ConfAlpha) * track.SmoothConfidence)
                    : rawConf;
            }

            // Eşleşmeyen eski izlerde kısa göz kırpma / kare atlamalarını tolere et
            for (int ti = _tracks.Count - 1; ti >= 0; ti--)
            {
                FaceTrack existing = _tracks[ti];
                if (matchedTrackIds.Contains(existing.TrackId)) continue;

                existing.MissedFrames++;
                if (existing.MissedFrames > MaxMissedFrames)
                {
                    _tracks.RemoveAt(ti);
                }
            }

            // Yeni tespit edilen yüzler için yeni takip başlat
            for (int di = 0; di < detectedRects.Length; di++)
            {
                if (matchedDetIndices.Contains(di)) continue;

                Rect det = ClampRect(detectedRects[di], frameWidth, frameHeight);
                var (rawLabel, rawConf) = predictor(det);
                FaceTrack added = new()
                {
                    TrackId = _nextTrackId++,
                    X = det.X,
                    Y = det.Y,
                    W = det.Width,
                    H = det.Height,
                    StableLabel = rawLabel,
                    SmoothConfidence = rawConf,
                    MissedFrames = 0
                };
                added.RecentLabels.Enqueue(rawLabel);
                _tracks.Add(added);
            }

            return _tracks
                .OrderBy(t => t.TrackId)
                .Select(t => new DetectedFace
                {
                    TrackId = t.TrackId,
                    BoundingBox = t.ToClampedRect(frameWidth, frameHeight),
                    PredictedLabel = t.StableLabel,
                    Confidence = t.SmoothConfidence,
                    Timestamp = DateTime.Now
                })
                .ToList();
        }
    }

    private static string ResolveMajorityLabel(Queue<string> recentLabels, string latestLabel)
    {
        if (recentLabels.Count < 3) return latestLabel;

        var top = recentLabels
            .GroupBy(l => l, StringComparer.OrdinalIgnoreCase)
            .Select(g => new { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .First();

        return top.Count >= 3 ? top.Label : latestLabel;
    }

    private static double ComputeIoU(Rect a, Rect b)
    {
        int ix1 = Math.Max(a.X, b.X);
        int iy1 = Math.Max(a.Y, b.Y);
        int ix2 = Math.Min(a.Right, b.Right);
        int iy2 = Math.Min(a.Bottom, b.Bottom);

        int iw = Math.Max(0, ix2 - ix1);
        int ih = Math.Max(0, iy2 - iy1);
        int inter = iw * ih;
        if (inter == 0) return 0.0;

        int union = (a.Width * a.Height) + (b.Width * b.Height) - inter;
        return union > 0 ? (double)inter / union : 0.0;
    }

    private static double CenterDistanceRatio(Rect a, Rect b)
    {
        double ax = a.X + (a.Width / 2.0);
        double ay = a.Y + (a.Height / 2.0);
        double bx = b.X + (b.Width / 2.0);
        double by = b.Y + (b.Height / 2.0);
        double dist = Math.Sqrt(((ax - bx) * (ax - bx)) + ((ay - by) * (ay - by)));
        double avgDim = Math.Max(1.0, (a.Width + a.Height + b.Width + b.Height) / 4.0);
        return dist / avgDim;
    }

    private static Rect ClampRect(Rect r, int width, int height)
    {
        int x = Math.Clamp(r.X, 0, Math.Max(0, width - 1));
        int y = Math.Clamp(r.Y, 0, Math.Max(0, height - 1));
        int w = Math.Clamp(r.Width, 1, Math.Max(1, width - x));
        int h = Math.Clamp(r.Height, 1, Math.Max(1, height - y));
        return new Rect(x, y, w, h);
    }
}
