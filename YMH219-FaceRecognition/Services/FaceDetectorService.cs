using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// Haar Cascade kullanarak görüntü karelerinde yüz tespiti yapan servis sınıfı.
/// </summary>
public class FaceDetectorService : IDisposable
{
    private readonly CascadeClassifier _cascade;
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

        IsModelLoaded = true;
    }

    public Rect[] DetectFaces(Mat bgrFrame)
    {
        if (bgrFrame.Empty())
        {
            return Array.Empty<Rect>();
        }

        using Mat gray = new();
        Cv2.CvtColor(bgrFrame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        return _cascade.DetectMultiScale(
            image: gray,
            scaleFactor: 1.12,
            minNeighbors: 5,
            flags: HaarDetectionTypes.ScaleImage,
            minSize: new OpenCvSharp.Size(48, 48));
    }

    public void Dispose()
    {
        _cascade.Dispose();
    }
}
