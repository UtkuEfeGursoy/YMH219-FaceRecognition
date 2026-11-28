using OpenCvSharp;

namespace YMH219_FaceRecognition.Models;

/// <summary>
/// Algılanan ve zamansal olarak takip edilen tek bir yüz bölgesini temsil eder.
/// </summary>
public class DetectedFace
{
    public int TrackId { get; set; }
    public Rect BoundingBox { get; set; }
    public string PredictedLabel { get; set; } = "Bilinmeyen";
    public double Confidence { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"{PredictedLabel} (%{Confidence:F1}) — [{BoundingBox.X}, {BoundingBox.Y}, {BoundingBox.Width}x{BoundingBox.Height}]";
    }
}
