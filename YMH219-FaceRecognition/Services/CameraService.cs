using System;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// VideoCapture üzerinden kamera açma, kare okuma ve güvenli kapatma işlemlerini yöneten servis.
/// </summary>
public class CameraService : IDisposable
{
    private VideoCapture? _capture;

    public bool IsRunning => _capture is not null && _capture.IsOpened();

    public void Start(int cameraIndex = 0)
    {
        Stop();
        VideoCapture capture = new(cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!capture.IsOpened())
        {
            capture.Dispose();
            capture = new VideoCapture(cameraIndex);
        }

        if (!capture.IsOpened())
        {
            capture.Dispose();
            throw new InvalidOperationException(
                "Kamera cihazına erişilemedi. Lütfen kameranın bağlı ve başka bir uygulama tarafından kullanılmadığından emin olun; " +
                "alternatif olarak 'Görüntü Seç' ile fotoğraf üzerinden test edebilirsiniz.");
        }

        capture.FrameWidth = 640;
        capture.FrameHeight = 480;
        _capture = capture;
    }

    public bool ReadFrame(Mat destination)
    {
        if (_capture is null || !_capture.IsOpened())
        {
            return false;
        }

        return _capture.Read(destination) && !destination.Empty();
    }

    public void Stop()
    {
        if (_capture is not null)
        {
            try { _capture.Release(); } catch { }
            _capture.Dispose();
            _capture = null;
        }
    }

    public void Dispose()
    {
        Stop();
    }
}
