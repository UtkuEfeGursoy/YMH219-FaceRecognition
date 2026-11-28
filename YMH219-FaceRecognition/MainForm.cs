using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YMH219_FaceRecognition.Models;
using YMH219_FaceRecognition.Services;
using YMH219_FaceRecognition.UI;

namespace YMH219_FaceRecognition;

public partial class MainForm : Form
{
    private FaceDetectorService? _detector;
    private readonly FaceRecognizerService _recognizer;
    private readonly CameraService _camera;

    private Mat? _lastRawFrame;
    private Rect[] _lastFaceRects = Array.Empty<Rect>();

    public MainForm()
    {
        InitializeComponent();
        _recognizer = new FaceRecognizerService();
        _camera = new CameraService();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        splitAna.FixedPanel = FixedPanel.Panel2;
        splitAna.Panel2MinSize = 350;
        splitAna.SplitterDistance = Math.Max(540, splitAna.ClientSize.Width - 390);

        try
        {
            _detector = new FaceDetectorService();
            int loadedSamples = _recognizer.TrainFromDirectory();
            RefreshDatasetList();
            SetBadge("Model Hazır", AppleTheme.SystemBlueBg, AppleTheme.SystemBlue, AppleTheme.SystemBlueHover);
            lblDurum.Text = $"Haar Cascade yüklendi. Kayıtlı örnek sayısı: {loadedSamples}";
        }
        catch (Exception ex)
        {
            SetBadge("Model Eksik / Hata", AppleTheme.SystemRedBg, AppleTheme.SystemRed, AppleTheme.SystemRedHover);
            lblDurum.Text = ex.Message;
            MessageBox.Show(ex.Message, "Model Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnKameraBaslat_Click(object? sender, EventArgs e)
    {
        if (_detector is null)
        {
            MessageBox.Show("Yüz algılama model dosyası yüklü olmadığı için kamera işleme başlatılamaz.", "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _camera.Start(0);
            cameraTimer.Start();
            btnKameraBaslat.Enabled = false;
            btnKameraDurdur.Enabled = true;
            SetBadge("Kamera Aktif", AppleTheme.SystemGreenBg, AppleTheme.SystemGreenDot, AppleTheme.SystemGreen);
            lblDurum.Text = "Canlı kamera akışı başlatıldı.";
        }
        catch (Exception ex)
        {
            SetBadge("Kamera Hatası", AppleTheme.SystemRedBg, AppleTheme.SystemRed, AppleTheme.SystemRedHover);
            MessageBox.Show(ex.Message, "Kamera Erişim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnKameraDurdur_Click(object? sender, EventArgs e)
    {
        StopCameraStream();
    }

    private void StopCameraStream()
    {
        cameraTimer.Stop();
        _camera.Stop();
        btnKameraBaslat.Enabled = true;
        btnKameraDurdur.Enabled = false;
        SetBadge("Kamera Durduruldu", AppleTheme.NeutralFill, AppleTheme.TextSecondary, AppleTheme.TextPrimary);
        lblDurum.Text = "Kamera durduruldu.";
    }

    private void BtnGoruntuSec_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Yüz Algılama İçin Görüntü Seç",
            Filter = "Resim Dosyaları (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        StopCameraStream();
        try
        {
            using Mat loaded = Cv2.ImRead(dialog.FileName, ImreadModes.Color);
            if (loaded.Empty())
            {
                throw new InvalidDataException("Seçilen görüntü dosyası okunamadı.");
            }

            ProcessAndDisplayFrame(loaded);
            SetBadge("Görüntü İşlendi", AppleTheme.SystemBlueBg, AppleTheme.SystemBlue, AppleTheme.SystemBlueHover);
            lblDurum.Text = $"Görüntü işlendi: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Görüntü işlenirken hata oluştu:\n{ex.Message}", "Görüntü Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CameraTimer_Tick(object? sender, EventArgs e)
    {
        using Mat frame = new();
        if (_camera.ReadFrame(frame))
        {
            ProcessAndDisplayFrame(frame);
        }
    }

    private void ProcessAndDisplayFrame(Mat sourceFrame)
    {
        if (_detector is null) return;

        _lastRawFrame?.Dispose();
        _lastRawFrame = sourceFrame.Clone();

        using Mat annotated = sourceFrame.Clone();
        Rect[] faces = _detector.DetectFaces(sourceFrame);
        _lastFaceRects = faces;

        List<DetectedFace> detectedList = new();
        foreach (Rect rect in faces)
        {
            Rect clamped = ClampRect(rect, sourceFrame.Width, sourceFrame.Height);
            using Mat faceCrop = new(sourceFrame, clamped);
            var (label, confidence) = _recognizer.Predict(faceCrop);

            detectedList.Add(new DetectedFace
            {
                BoundingBox = clamped,
                PredictedLabel = label,
                Confidence = confidence,
                Timestamp = DateTime.Now
            });

            Scalar boxColor = label is "Bilinmeyen" or "Eğitilmedi"
                ? new Scalar(0, 149, 255)
                : new Scalar(89, 199, 52);

            Cv2.Rectangle(annotated, clamped, boxColor, 2);
            string tag = _recognizer.SampleCount > 0 ? $"{label} (%{confidence:F1})" : "Yüz Algılandı";
            int textY = Math.Max(22, clamped.Y - 8);
            Cv2.PutText(annotated, tag, new OpenCvSharp.Point(clamped.X, textY),
                HersheyFonts.HersheySimplex, 0.65, boxColor, 2);
        }

        Bitmap bmp = BitmapConverter.ToBitmap(annotated);
        Image? oldImage = picGoruntu.Image;
        picGoruntu.Image = bmp;
        oldImage?.Dispose();

        lstAlgilananYuzler.BeginUpdate();
        try
        {
            lstAlgilananYuzler.Items.Clear();
            if (detectedList.Count == 0)
            {
                lstAlgilananYuzler.Items.Add("Bu karede yüz algılanmadı.");
            }
            else
            {
                foreach (DetectedFace df in detectedList)
                {
                    lstAlgilananYuzler.Items.Add(df.ToString());
                }
            }
        }
        finally
        {
            lstAlgilananYuzler.EndUpdate();
        }
    }

    private void BtnOrnekEkle_Click(object? sender, EventArgs e)
    {
        if (_lastRawFrame is null || _lastRawFrame.Empty() || _lastFaceRects.Length == 0)
        {
            MessageBox.Show("Örnek eklemek için önce kamera veya görüntü üzerinden en az bir yüz algılanmalıdır.", "Yüz Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string label = txtEtiket.Text.Trim();
        if (string.IsNullOrWhiteSpace(label))
        {
            MessageBox.Show("Lütfen kişi etiketi alanına bir isim/etiket yazın.", "Eksik Etiket", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtEtiket.Focus();
            return;
        }

        try
        {
            Rect first = ClampRect(_lastFaceRects[0], _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat crop = new(_lastRawFrame, first);
            string savedPath = _recognizer.AddSample(crop, label);
            RefreshDatasetList();
            ProcessAndDisplayFrame(_lastRawFrame);
            lblDurum.Text = $"'{label}' sınıfına yeni örnek eklendi: {Path.GetFileName(savedPath)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Örnek eklenemedi:\n{ex.Message}", "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnYuzuKaydet_Click(object? sender, EventArgs e)
    {
        if (_lastRawFrame is null || _lastRawFrame.Empty() || _lastFaceRects.Length == 0)
        {
            MessageBox.Show("Kaydedilecek algılanmış yüz bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            string capturesDir = Path.Combine(AppContext.BaseDirectory, "Captures");
            Directory.CreateDirectory(capturesDir);
            Rect first = ClampRect(_lastFaceRects[0], _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat crop = new(_lastRawFrame, first);
            string outFile = Path.Combine(capturesDir, $"face_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            Cv2.ImWrite(outFile, crop);
            lblDurum.Text = $"Algılanan yüz kaydedildi: {outFile}";
            MessageBox.Show($"Algılanan yüz dosyaya kaydedildi:\n{outFile}", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Yüz kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnVeriSetiYenile_Click(object? sender, EventArgs e)
    {
        int count = _recognizer.TrainFromDirectory();
        RefreshDatasetList();
        if (_lastRawFrame is not null && !_lastRawFrame.Empty())
        {
            ProcessAndDisplayFrame(_lastRawFrame);
        }
        lblDurum.Text = $"Veri seti yeniden yüklendi. Toplam {count} örnek aktif.";
    }

    private void RefreshDatasetList()
    {
        lstSiniflar.BeginUpdate();
        try
        {
            lstSiniflar.Items.Clear();
            if (_recognizer.LabelCounts.Count == 0)
            {
                lstSiniflar.Items.Add("Henüz yerel örnek sınıf eklenmedi.");
                lstSiniflar.Items.Add($"Klasör: {_recognizer.DatasetRoot}");
            }
            else
            {
                foreach (var kvp in _recognizer.LabelCounts)
                {
                    lstSiniflar.Items.Add($"{kvp.Key} — {kvp.Value} örnek");
                }
            }
        }
        finally
        {
            lstSiniflar.EndUpdate();
        }
    }

    private void SetBadge(string text, Color bg, Color dot, Color fg)
    {
        badgeDurum.BadgeBackColor = bg;
        badgeDurum.DotColor = dot;
        badgeDurum.BadgeTextColor = fg;
        badgeDurum.Text = text;
    }

    private static Rect ClampRect(Rect r, int width, int height)
    {
        int x = Math.Max(0, r.X);
        int y = Math.Max(0, r.Y);
        int w = Math.Min(r.Width, width - x);
        int h = Math.Min(r.Height, height - y);
        return new Rect(x, y, Math.Max(1, w), Math.Max(1, h));
    }

    private void PicGoruntu_Paint(object? sender, PaintEventArgs e)
    {
        if (picGoruntu.Image is not null) return;

        using Font titleFont = new("Segoe UI", 12F, FontStyle.Bold);
        using Font subFont = new("Segoe UI", 9.5F, FontStyle.Regular);
        using SolidBrush titleBrush = new(Color.FromArgb(242, 242, 247));
        using SolidBrush subBrush = new(Color.FromArgb(142, 142, 147));
        using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        int midY = picGoruntu.Height / 2;
        e.Graphics.DrawString("Kamera veya Görüntü Bekleniyor", titleFont, titleBrush,
            new RectangleF(20, midY - 34, picGoruntu.Width - 40, 30), fmt);
        e.Graphics.DrawString("'Kamera Başlat' veya 'Görüntü Seç' butonunu kullanın", subFont, subBrush,
            new RectangleF(20, midY, picGoruntu.Width - 40, 26), fmt);
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        StopCameraStream();
        _lastRawFrame?.Dispose();
        _detector?.Dispose();
        _camera.Dispose();
    }
}
