#nullable enable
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
    private static readonly Color UnknownRed = Color.FromArgb(239, 68, 68);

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
        try
        {
            _detector = new FaceDetectorService();
            int loadedSamples = _recognizer.TrainFromDirectory();
            RefreshDatasetList();
            SetModelBadge("Model Hazır (Haar + LBPH)", VisionTheme.CyanSoft, Color.FromArgb(165, 243, 252));
            lblStageStatus.Text = loadedSamples == 0 ? "Veri seti boş (0)" : $"{loadedSamples} örnek hazır";

            string[] args = Environment.GetCommandLineArgs();
            if (Array.Exists(args, a => a is "--demo" or "--demo-red"))
            {
                BeginInvoke(() => BtnDemoTest_Click(this, EventArgs.Empty));
            }
            else if (Array.Exists(args, a => a == "--demo-mixed"))
            {
                BeginInvoke(RunMixedDemoShowcase);
            }
        }
        catch (Exception ex)
        {
            SetModelBadge("Model Eksik", VisionTheme.RoseSoft, Color.FromArgb(254, 205, 211));
            lblStageStatus.Text = "Hata";
            MessageBox.Show(ex.Message, "Model Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RunMixedDemoShowcase()
    {
        string demoPath = Path.Combine(AppContext.BaseDirectory, "Samples", "demo_yuzler.png");
        if (!File.Exists(demoPath)) return;

        _recognizer.ResetDataset();
        LoadAndProcessImage(demoPath);
        if (_lastRawFrame is not null && _lastFaceRects.Length > 0)
        {
            Rect first = ClampRect(_lastFaceRects[0], _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat crop = new(_lastRawFrame, first);
            _recognizer.AddSample(crop, "Utku_Ornek");
            RefreshDatasetList();
            ProcessAndDisplayFrame(_lastRawFrame);
            SetModelBadge("1 Tanındı (Yeşil) • 1 Yabancı (Kırmızı)", VisionTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
            lblStageStatus.Text = "Karışık doğrulama";
        }
    }

    private void SetModelBadge(string text, Color bg, Color fg)
    {
        lblModelBadge.BackColor = bg;
        lblModelBadge.ForeColor = fg;
        lblModelBadge.Text = text;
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
            SetModelBadge("Canlı Kamera Aktif (25 FPS)", VisionTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
            lblStageStatus.Text = "Kamera açık";
        }
        catch (Exception ex)
        {
            SetModelBadge("Kamera Hatası", VisionTheme.RoseSoft, Color.FromArgb(254, 205, 211));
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
        SetModelBadge("Kamera Durduruldu", VisionTheme.CardBg, VisionTheme.TextDim);
        lblStageStatus.Text = "Beklemede";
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
            int knownCount = 0;
            foreach (var item in lstAlgilananYuzler.Items)
            {
                if (item is DetectedFace df && IsKnownFace(df)) knownCount++;
            }
            if (_lastFaceRects.Length > 0 && knownCount == 0)
            {
                SetModelBadge($"Tanınmayan Yüz • {_lastFaceRects.Length} Kırmızı", VisionTheme.RoseSoft, Color.FromArgb(254, 205, 211));
            }
            else
            {
                SetModelBadge($"Görüntü İşlendi • {_lastFaceRects.Length} Yüz", VisionTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
            }
            lblStageStatus.Text = Path.GetFileName(imagePath);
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

    private static bool IsKnownFace(DetectedFace df) =>
        df.PredictedLabel is not ("Tanınmayan Kişi" or "Bilinmeyen" or "Eğitilmedi");

    private void ProcessAndDisplayFrame(Mat sourceFrame)
    {
        if (_detector is null || sourceFrame.Empty()) return;

        Mat nextRaw = sourceFrame.Clone();
        if (!ReferenceEquals(_lastRawFrame, nextRaw))
        {
            _lastRawFrame?.Dispose();
            _lastRawFrame = nextRaw;
        }

        Rect[] faces = _detector.DetectFaces(_lastRawFrame);
        _lastFaceRects = faces;

        List<DetectedFace> detectedList = new();
        foreach (Rect rect in faces)
        {
            Rect clamped = ClampRect(rect, _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat faceCrop = new(_lastRawFrame, clamped);
            var (label, confidence) = _recognizer.Predict(faceCrop);

            detectedList.Add(new DetectedFace
            {
                BoundingBox = clamped,
                PredictedLabel = label,
                Confidence = confidence,
                Timestamp = DateTime.Now
            });
        }

        Bitmap bmp = BitmapConverter.ToBitmap(_lastRawFrame);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            foreach (DetectedFace df in detectedList)
            {
                bool known = IsKnownFace(df);
                Color boxColor = known ? VisionTheme.Emerald : UnknownRed;
                Rectangle r = new(df.BoundingBox.X, df.BoundingBox.Y, df.BoundingBox.Width, df.BoundingBox.Height);

                using Pen borderPen = new(Color.FromArgb(205, boxColor), 2.2f);
                g.DrawRectangle(borderPen, r);

                int cLen = Math.Max(12, Math.Min(r.Width, r.Height) / 5);
                using Pen cornerPen = new(boxColor, 3.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Left, r.Top + cLen), new System.Drawing.Point(r.Left, r.Top), new System.Drawing.Point(r.Left + cLen, r.Top) });
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Right - cLen, r.Top), new System.Drawing.Point(r.Right, r.Top), new System.Drawing.Point(r.Right, r.Top + cLen) });
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Left, r.Bottom - cLen), new System.Drawing.Point(r.Left, r.Bottom), new System.Drawing.Point(r.Left + cLen, r.Bottom) });
                g.DrawLines(cornerPen, new[] { new System.Drawing.Point(r.Right - cLen, r.Bottom), new System.Drawing.Point(r.Right, r.Bottom), new System.Drawing.Point(r.Right, r.Bottom - cLen) });

                string tag = known
                    ? $"{df.PredictedLabel} • %{df.Confidence:F1}"
                    : _recognizer.SampleCount == 0
                        ? "Tanınmayan Kişi"
                        : $"Tanınmayan Kişi • %{df.Confidence:F0}";

                using Font tagFont = new("Segoe UI", 9.5F, FontStyle.Bold);
                System.Drawing.Size tagSize = TextRenderer.MeasureText(tag, tagFont);
                int pillW = tagSize.Width + 16;
                int pillH = 24;
                int pillY = Math.Max(4, r.Top - pillH - 6);
                RectangleF pillRect = new(r.Left, pillY, pillW, pillH);

                using GraphicsPath pillPath = VisionTheme.CreateRoundedRect(pillRect, 8f);
                using SolidBrush pillBg = new(boxColor);
                g.FillPath(pillBg, pillPath);

                TextRenderer.DrawText(g, tag, tagFont, Rectangle.Round(pillRect), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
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
            if (lstAlgilananYuzler.Items.Count > 0) lstAlgilananYuzler.SelectedIndex = 0;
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
            int idx = Math.Clamp(lstAlgilananYuzler.SelectedIndex, 0, _lastFaceRects.Length - 1);
            Rect target = ClampRect(_lastFaceRects[idx], _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat crop = new(_lastRawFrame, target);
            string savedPath = _recognizer.AddSample(crop, label);
            RefreshDatasetList();
            ProcessAndDisplayFrame(_lastRawFrame);
            SetModelBadge($"Eğitildi: {label}", VisionTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
            lblStageStatus.Text = $"Örnek eklendi: {Path.GetFileName(savedPath)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Örnek eklenemedi:\n{ex.Message}", "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnVerileriSifirla_Click(object? sender, EventArgs e)
    {
        try
        {
            _recognizer.ResetDataset();
            RefreshDatasetList();
            if (_lastRawFrame is not null && !_lastRawFrame.Empty())
            {
                ProcessAndDisplayFrame(_lastRawFrame);
            }
            SetModelBadge("Veri Seti Sıfırlandı", VisionTheme.RoseSoft, Color.FromArgb(254, 205, 211));
            lblStageStatus.Text = "Tüm yüz verileri silindi";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Veri seti sıfırlanamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            int idx = Math.Clamp(lstAlgilananYuzler.SelectedIndex, 0, _lastFaceRects.Length - 1);
            Rect target = ClampRect(_lastFaceRects[idx], _lastRawFrame.Width, _lastRawFrame.Height);
            using Mat crop = new(_lastRawFrame, target);
            string outFile = Path.Combine(capturesDir, $"face_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            Cv2.ImWrite(outFile, crop);
            lblStageStatus.Text = Path.GetFileName(outFile);
            MessageBox.Show($"Algılanan yüz dosyaya kaydedildi:\n{outFile}", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Yüz kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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
                lstSiniflar.Items.Add("Kayıtlı kişi yok — tüm yüzler kırmızı işaretlenir.");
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

        using SolidBrush bg = new(VisionTheme.InspectorBg);
        g.FillRectangle(bg, e.Bounds);

        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Rectangle card = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = VisionTheme.CreateRoundedRect(card, 8f);
        using SolidBrush cardBg = new(VisionTheme.CardBg);
        using Pen cardBorder = new(selected ? VisionTheme.Cyan : VisionTheme.CardBorder, selected ? 1.4f : 1f);
        g.FillPath(cardBg, path);
        g.DrawPath(cardBorder, path);

        bool known = IsKnownFace(df);
        Color accent = known ? VisionTheme.Emerald : UnknownRed;

        using Font lblFont = new("Segoe UI", 9.2F, FontStyle.Bold);
        using Font pctFont = new("Consolas", 8.8F, FontStyle.Bold);

        string displayTitle = known ? df.PredictedLabel : $"#{e.Index + 1} {df.PredictedLabel}";
        TextRenderer.DrawText(g, displayTitle, lblFont,
            new Rectangle(card.X + 10, card.Y + 3, card.Width - 108, 21), VisionTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        string rightText = _recognizer.SampleCount == 0 && !known ? "Kayıtsız" : $"%{df.Confidence:F1}";
        TextRenderer.DrawText(g, rightText, pctFont,
            new Rectangle(card.Right - 94, card.Y + 3, 86, 21), accent,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        int trackW = Math.Max(40, card.Width - 20);
        RectangleF track = new(card.X + 10, card.Y + 26, trackW, 6);
        using GraphicsPath trackPath = VisionTheme.CreateRoundedRect(track, 3f);
        using SolidBrush trackBrush = new(VisionTheme.InputBg);
        g.FillPath(trackBrush, trackPath);

        double ratio = known ? Math.Clamp(df.Confidence / 100.0, 0.08, 1.0) : 1.0;
        float fillW = Math.Max(6f, trackW * (float)ratio);
        using GraphicsPath fillPath = VisionTheme.CreateRoundedRect(new RectangleF(track.X, track.Y, fillW, track.Height), 3f);
        using SolidBrush fillBrush = new(known ? accent : Color.FromArgb(180, UnknownRed));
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

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int cx = picGoruntu.Width / 2;
        int cy = (picGoruntu.Height - 40) / 2;
        using Pen reticlePen = new(Color.FromArgb(70, 6, 182, 212), 1.5f);
        g.DrawEllipse(reticlePen, cx - 90, cy - 90, 180, 180);
        g.DrawLine(reticlePen, cx - 115, cy, cx - 70, cy);
        g.DrawLine(reticlePen, cx + 70, cy, cx + 115, cy);
        g.DrawLine(reticlePen, cx, cy - 115, cx, cy - 70);
        g.DrawLine(reticlePen, cx, cy + 70, cx, cy + 115);

        using Font titleFont = new("Consolas", 11.5F, FontStyle.Bold);
        using Font subFont = new("Segoe UI", 9F, FontStyle.Regular);
        using SolidBrush titleBrush = new(VisionTheme.TextBright);
        using SolidBrush subBrush = new(VisionTheme.TextDim);
        using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        int textY = cy + 110;
        g.DrawString("KAMERA VEYA GÖRÜNTÜ BEKLENİYOR", titleFont, titleBrush,
            new RectangleF(20, textY, picGoruntu.Width - 40, 26), fmt);
        g.DrawString("Alttaki kamera kontrol çubuğundan 'Kamera Başlat', 'Görüntü Seç' veya 'Demo Testi' kullanın", subFont, subBrush,
            new RectangleF(20, textY + 28, picGoruntu.Width - 40, 22), fmt);
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        StopCameraStream();
        _lastRawFrame?.Dispose();
        _detector?.Dispose();
        _camera.Dispose();
    }
}
