#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

/// <summary>
/// VideoCapture üzerinden arka planda sıfır gecikmeli kare yakalayan ve güvenli kapatma sağlayan kamera servisi.
/// </summary>
public class CameraService : IDisposable
{
    private readonly object _frameLock = new();
    private VideoCapture? _capture;
    private Mat? _latestFrame;
    private long _frameSequence;
    private CancellationTokenSource? _cts;
    private Task? _captureTask;

    public bool IsRunning => _capture is not null && _capture.IsOpened();

    public void Start(int cameraIndex = 0)
    {
        Stop();
        VideoCapture capture = new(cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!capture.IsOpened())
        {
            capture.Dispose();
            capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.ANY);
        }

        if (!capture.IsOpened())
        {
            capture.Dispose();
            throw new InvalidOperationException(
                "Kamera cihazına erişilemedi. Lütfen kameranın bağlı ve başka bir uygulama tarafından kullanılmadığından emin olun; " +
                "alternatif olarak 'Görüntü Seç' ile fotoğraf üzerinden test edebilirsiniz.");
        }

        capture.BufferSize = 1;
        capture.FrameWidth = 640;
        capture.FrameHeight = 480;
        capture.Fps = 30;
        _capture = capture;

        CancellationTokenSource cts = new();
        _cts = cts;
        CancellationToken token = cts.Token;
        _captureTask = Task.Factory.StartNew(
            () => CaptureLoop(capture, token),
            token,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);
    }

    private void CaptureLoop(VideoCapture capture, CancellationToken token)
    {
        using Mat scratch = new();
        while (!token.IsCancellationRequested)
        {
            try
            {
                if (!capture.IsOpened()) break;
                if (capture.Read(scratch) && !scratch.Empty())
                {
                    Mat clone = scratch.Clone();
                    lock (_frameLock)
                    {
                        _latestFrame?.Dispose();
                        _latestFrame = clone;
                        _frameSequence++;
                    }
                }
                else
                {
                    Thread.Sleep(5);
                }
            }
            catch
            {
                if (token.IsCancellationRequested) break;
                Thread.Sleep(10);
            }
        }
    }

    /// <summary>
    /// Yeni kamera karesi mevcutsa klonlayıp döndürür; UI iş parçacığını bloklamaz.
    /// </summary>
    public bool TryGetLatestFrame(ref long lastSeenSequence, out Mat? frameClone)
    {
        lock (_frameLock)
        {
            if (!IsRunning || _latestFrame is null || _latestFrame.Empty() || _frameSequence == lastSeenSequence)
            {
                frameClone = null;
                return false;
            }

            lastSeenSequence = _frameSequence;
            frameClone = _latestFrame.Clone();
            return true;
        }
    }

    public bool ReadFrame(Mat destination)
    {
        lock (_frameLock)
        {
            if (_latestFrame is not null && !_latestFrame.Empty())
            {
                _latestFrame.CopyTo(destination);
                return true;
            }
        }

        if (_capture is null || !_capture.IsOpened())
        {
            return false;
        }

        return _capture.Read(destination) && !destination.Empty();
    }

    public void Stop()
    {
        CancellationTokenSource? cts = _cts;
        Task? captureTask = _captureTask;
        _cts = null;
        _captureTask = null;

        if (cts is not null)
        {
            try { cts.Cancel(); } catch { }
        }

        if (captureTask is not null)
        {
            try { captureTask.Wait(500); } catch { }
        }

        cts?.Dispose();

        lock (_frameLock)
        {
            _latestFrame?.Dispose();
            _latestFrame = null;
            _frameSequence = 0;
        }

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
