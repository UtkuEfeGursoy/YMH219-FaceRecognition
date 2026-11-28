using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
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
        Shown += (_, _) =>
        {
            int avail = splitAna.ClientSize.Width;
            if (avail > 720)
            {
                splitAna.Panel2MinSize = 350;
                splitAna.Panel1MinSize = 360;
                splitAna.FixedPanel = FixedPanel.Panel2;
                splitAna.SplitterDistance = Math.Clamp(avail - 395, 360, avail - 350);
            }
        };

        try
        {
            _detector = new FaceDetectorService();
            int loadedSamples = _recognizer.TrainFromDirectory();
            RefreshDatasetList();
            headerBar.SetBadge("Model Hazır", StudioTheme.RoyalBlueSoft, StudioTheme.RoyalBlueHover, StudioTheme.RoyalBlue);
            footerBar.SetStatus($"Haar Cascade yüklendi. Kayıtlı örnek sayısı: {loadedSamples}", "Yerel LBPH Aktif", StudioTheme.Emerald);
        }
        catch (Exception ex)
        {
            headerBar.SetBadge("Model Eksik", StudioTheme.RoseSoft, StudioTheme.RoseHover, StudioTheme.Rose);
            footerBar.SetStatus(ex.Message, "Hata", StudioTheme.Rose);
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
            headerBar.SetBadge("Kamera Aktif", StudioTheme.EmeraldSoft, StudioTheme.EmeraldHover, StudioTheme.Emerald);
            footerBar.SetStatus("Canlı kamera akışı başlatıldı.", "25 FPS", StudioTheme.Emerald);
        }
        catch (Exception ex)
        {
            headerBar.SetBadge("Kamera Hatası", StudioTheme.RoseSoft, StudioTheme.RoseHover, StudioTheme.Rose);
            MessageBox.Show(ex.Message, "Kamera Erişim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnKameraDurdur_Click(object? sender, EventArgs e) => StopCameraStream();

    private void StopCameraStream()
    {
        cameraTimer.Stop();
        _camera.Stop();
        btnKameraBaslat.Enabled = true;
        btnKameraDurdur.Enabled = false;
        headerBar.SetBadge("Kamera Durduruldu", StudioTheme.NeutralFill, StudioTheme.TextSecondary, StudioTheme.TextMuted);
        footerBar.SetStatus("Kamera durduruldu.", null, StudioTheme.TextMuted);
    }

    private void BtnGoruntuSec_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Yüz Algılama İçin Görüntü Seç",
            Filter = "Resim Dosyaları (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;
        LoadAndProcessImage(dialog.FileName);
    }

    private void BtnDemoTest_Click(object? sender, EventArgs e)
    {
        string demoPath = Path.Combine(AppContext.BaseDirectory, "Samples", "demo_yuzler.png");
        if (!File.Exists(demoPath))
        {
            MessageBox.Show($"Demo görüntüsü bulunamadı: {demoPath}", "Demo Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LoadAndProcessImage(demoPath);
    }

    private void LoadAndProcessImage(string imagePath)
    {
        StopCameraStream();
        try
        {
            using Mat loaded = Cv2.ImRead(imagePath, ImreadModes.Color);
            if (loaded.Empty()) throw new InvalidDataException("Seçilen görüntü dosyası okunamadı.");

            ProcessAndDisplayFrame(loaded);
            headerBar.SetBadge("Görüntü İşlendi", StudioTheme.RoyalBlueSoft, StudioTheme.RoyalBlueHover, StudioTheme.RoyalBlue);
            footerBar.SetStatus($"Görüntü işlendi: {Path.GetFileName(imagePath)}", $"{_lastFaceRects.Length} yüz bulundu", StudioTheme.RoyalBlue);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Görüntü işlenirken hata oluştu:\n{ex.Message}", "Görüntü Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CameraTimer_Tick(object? sender, EventArgs e)
    {
        using Mat frame = new();
        if (_camera.ReadFrame(frame)) ProcessAndDisplayFrame(frame);
    }

    private void ProcessAndDisplayFrame(Mat sourceFrame)
    {
        if (_detector is null) return;

        _lastRawFrame?.Dispose();
        _lastRawFrame = sourceFrame.Clone();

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
        }

        // GDI+ ile tam Türkçe karakter destekli köşe çerçeveleri ve yuvarlatılmış etiket kapsülleri
        Bitmap bmp = BitmapConverter.ToBitmap(sourceFrame);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            foreach (DetectedFace df in detectedList)
            {
                bool known = df.PredictedLabel is not ("Bilinmeyen" or "Eğitilmedi");
                Color boxColor = known ? Color.FromArgb(16, 185, 129) : Color.FromArgb(245, 158, 11);
                Rectangle r = new(df.BoundingBox.X, df.BoundingBox.Y, df.BoundingBox.Width, df.BoundingBox.Height);

                using Pen borderPen = new(Color.FromArgb(190, boxColor), 2f);
                g.DrawRectangle(borderPen, r);

                // Köşe vizör vurguları
                int cLen = Math.Max(12, Math.Min(r.Width, r.Height) / 5);
                using Pen cornerPen = new(boxColor, 3.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Left, r.Top + cLen), new System.Drawing.Point(r.Left, r.Top), new System.Drawing.Point(r.Left + cLen, r.Top) });
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Right - cLen, r.Top), new System.Drawing.Point(r.Right, r.Top), new System.Drawing.Point(r.Right, r.Top + cLen) });
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Left, r.Bottom - cLen), new System.Drawing.Point(r.Left, r.Bottom), new System.Drawing.Point(r.Left + cLen, r.Bottom) });
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Right - cLen, r.Bottom), new System.Drawing.Point(r.Right, r.Bottom), new System.Drawing.Point(r.Right, r.Bottom - cLen) });

                string tag = _recognizer.SampleCount > 0 ? $"{df.PredictedLabel} • %{df.Confidence:F1}" : "Yüz Algılandı";
                using Font tagFont = new("Segoe UI", 9.5F, FontStyle.Bold);
                System.Drawing.Size tagSize = TextRenderer.MeasureText(tag, tagFont);
                int pillW = tagSize.Width + 16;
                int pillH = 24;
                int pillY = Math.Max(4, r.Top - pillH - 6);
                RectangleF pillRect = new(r.Left, pillY, pillW, pillH);

                using GraphicsPath pillPath = StudioTheme.CreateRoundedRect(pillRect, 8f);
                using SolidBrush pillBg = new(boxColor);
                g.FillPath(pillBg, pillPath);

                TextRenderer.DrawText(g, tag, tagFont, Rectangle.Round(pillRect), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        Image? oldImage = picGoruntu.Image;
        picGoruntu.Image = bmp;
        oldImage?.Dispose();

        tileAlgilanan.UpdateMetric("Algılanan Yüz", detectedList.Count.ToString());

        lstAlgilananYuzler.BeginUpdate();
        try
        {
            lstAlgilananYuzler.Items.Clear();
            foreach (DetectedFace df in detectedList) lstAlgilananYuzler.Items.Add(df);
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
            txtEtiket.Inner.Focus();
            return;
        }

        try
        {
            Rect first = ClampRect(_lastFaceRects[0], _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat crop = new(_lastRawFrame, first);
            string savedPath = _recognizer.AddSample(crop, label);
            RefreshDatasetList();
            ProcessAndDisplayFrame(_lastRawFrame);
            footerBar.SetStatus($"'{label}' sınıfına yeni örnek eklendi ({Path.GetFileName(savedPath)}).", null, StudioTheme.Emerald);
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
            footerBar.SetStatus($"Algılanan yüz kaydedildi: {Path.GetFileName(outFile)}", null, StudioTheme.Emerald);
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
        if (_lastRawFrame is not null && !_lastRawFrame.Empty()) ProcessAndDisplayFrame(_lastRawFrame);
        footerBar.SetStatus($"Veri seti yeniden yüklendi. Toplam {count} örnek aktif.", null, StudioTheme.RoyalBlue);
    }

    private void RefreshDatasetList()
    {
        tileSiniflar.UpdateMetric("Kayıtlı Sınıf", _recognizer.LabelCounts.Count.ToString());
        lstSiniflar.BeginUpdate();
        try
        {
            lstSiniflar.Items.Clear();
            if (_recognizer.LabelCounts.Count == 0)
            {
                lstSiniflar.Items.Add("Henüz yerel örnek sınıf eklenmedi.");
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

    private void LstAlgilananYuzler_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstAlgilananYuzler.Items.Count) return;
        if (lstAlgilananYuzler.Items[e.Index] is not DetectedFace df) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(StudioTheme.CardSurface);
        g.FillRectangle(bg, e.Bounds);

        Rectangle card = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(card, 8f);
        using SolidBrush cardBg = new(StudioTheme.InputSurface);
        using Pen cardBorder = new(StudioTheme.CardBorder, 1f);
        g.FillPath(cardBg, path);
        g.DrawPath(cardBorder, path);

        bool known = df.PredictedLabel is not ("Bilinmeyen" or "Eğitilmedi");
        Color accent = known ? StudioTheme.Emerald : StudioTheme.Amber;

        TextRenderer.DrawText(g, df.PredictedLabel, new Font("Segoe UI", 9.5F, FontStyle.Bold),
            new Rectangle(card.X + 10, card.Y + 4, card.Width - 85, 18), StudioTheme.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        TextRenderer.DrawText(g, $"%{df.Confidence:F1}", new Font("Segoe UI", 9F, FontStyle.Bold),
            new Rectangle(card.Right - 72, card.Y + 4, 62, 18), accent,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        int trackW = Math.Max(40, card.Width - 20);
        RectangleF track = new(card.X + 10, card.Y + 26, trackW, 6);
        using GraphicsPath trackPath = StudioTheme.CreateRoundedRect(track, 3f);
        using SolidBrush trackBrush = new(StudioTheme.NeutralFill);
        g.FillPath(trackBrush, trackPath);

        float fillW = Math.Max(4f, trackW * (float)Math.Clamp(df.Confidence / 100.0, 0.0, 1.0));
        using GraphicsPath fillPath = StudioTheme.CreateRoundedRect(new RectangleF(track.X, track.Y, fillW, track.Height), 3f);
        using SolidBrush fillBrush = new(accent);
        g.FillPath(fillBrush, fillPath);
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
        using SolidBrush titleBrush = new(Color.FromArgb(248, 250, 252));
        using SolidBrush subBrush = new(Color.FromArgb(148, 163, 184));
        using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        int midY = picGoruntu.Height / 2;
        e.Graphics.DrawString("Kamera veya Görüntü Bekleniyor", titleFont, titleBrush,
            new RectangleF(20, midY - 34, picGoruntu.Width - 40, 30), fmt);
        e.Graphics.DrawString("'Kamera Başlat', 'Görüntü Seç' veya 'Demo Testi' butonunu kullanın", subFont, subBrush,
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
