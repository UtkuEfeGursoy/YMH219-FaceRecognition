#nullable enable
using System.Drawing;
using System.Windows.Forms;
using YMH219_FaceRecognition.UI;

namespace YMH219_FaceRecognition;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    // Zero top bar: Full-height Darkroom Vision Stage (Left) + Right Biometric Inspector (Right)
    private Panel pnlInspector = null!;
    private Label lblBrand = null!;
    private Label lblModelBadge = null!;
    private VisionKpiBox tileAlgilanan = null!;
    private VisionKpiBox tileSiniflar = null!;
    private Label lblAlgilananBaslik = null!;
    private ListBox lstAlgilananYuzler = null!;
    private Label lblEgitimBaslik = null!;
    private Label lblKisiEtiketi = null!;
    private VisionTextInput txtEtiket = null!;
    private VisionButton btnOrnekEkle = null!;
    private VisionButton btnVerileriSifirla = null!;
    private Label lblSiniflarBaslik = null!;
    private ListBox lstSiniflar = null!;

    private Panel pnlStage = null!;
    private PictureBox picGoruntu = null!;
    private Panel pnlCameraDock = null!;
    private VisionButton btnKameraBaslat = null!;
    private VisionButton btnKameraDurdur = null!;
    private VisionButton btnGoruntuSec = null!;
    private VisionButton btnDemoTest = null!;
    private VisionButton btnYuzuKaydet = null!;
    private Label lblStageStatus = null!;

    private System.Windows.Forms.Timer cameraTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlInspector = new Panel();
        lblBrand = new Label();
        lblModelBadge = new Label();
        tileAlgilanan = new VisionKpiBox();
        tileSiniflar = new VisionKpiBox();
        lblAlgilananBaslik = new Label();
        lstAlgilananYuzler = new ListBox();
        lblEgitimBaslik = new Label();
        lblKisiEtiketi = new Label();
        txtEtiket = new VisionTextInput();
        btnOrnekEkle = new VisionButton();
        btnVerileriSifirla = new VisionButton();
        lblSiniflarBaslik = new Label();
        lstSiniflar = new ListBox();

        pnlStage = new Panel();
        picGoruntu = new PictureBox();
        pnlCameraDock = new Panel();
        btnKameraBaslat = new VisionButton();
        btnKameraDurdur = new VisionButton();
        btnGoruntuSec = new VisionButton();
        btnDemoTest = new VisionButton();
        btnYuzuKaydet = new VisionButton();
        lblStageStatus = new Label();

        cameraTimer = new System.Windows.Forms.Timer(components);

        pnlInspector.SuspendLayout();
        pnlStage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        pnlCameraDock.SuspendLayout();
        SuspendLayout();

        // Right Biometric Inspector (365px fixed dock)
        pnlInspector.Dock = DockStyle.Right;
        pnlInspector.Width = 365;
        pnlInspector.BackColor = VisionTheme.InspectorBg;
        pnlInspector.Padding = new Padding(16);
        pnlInspector.Controls.AddRange(new Control[]
        {
            lblBrand, lblModelBadge, tileAlgilanan, tileSiniflar,
            lblAlgilananBaslik, lstAlgilananYuzler,
            lblEgitimBaslik, lblKisiEtiketi, txtEtiket, btnOrnekEkle, btnVerileriSifirla,
            lblSiniflarBaslik, lstSiniflar
        });
        pnlInspector.Resize += (_, _) =>
        {
            lstSiniflar.Height = Math.Max(80, pnlInspector.ClientSize.Height - lstSiniflar.Top - 16);
        };

        lblBrand.Location = new Point(16, 14);
        lblBrand.Size = new Size(333, 22);
        lblBrand.Font = new Font("Consolas", 11F, FontStyle.Bold);
        lblBrand.ForeColor = VisionTheme.Cyan;
        lblBrand.Text = "VISION OS // BIOMETRIC LAB";

        lblModelBadge.Location = new Point(16, 40);
        lblModelBadge.Size = new Size(333, 26);
        lblModelBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblModelBadge.BackColor = VisionTheme.CyanSoft;
        lblModelBadge.ForeColor = Color.FromArgb(165, 243, 252);
        lblModelBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblModelBadge.Text = "Model Hazır (Haar + LBPH)";

        tileAlgilanan.Location = new Point(16, 76);
        tileAlgilanan.Size = new Size(162, 56);
        tileAlgilanan.AccentColor = VisionTheme.Cyan;
        tileAlgilanan.Caption = "Algılanan Yüz";
        tileAlgilanan.ValueText = "0";

        tileSiniflar.Location = new Point(187, 76);
        tileSiniflar.Size = new Size(162, 56);
        tileSiniflar.AccentColor = VisionTheme.Emerald;
        tileSiniflar.Caption = "Kayıtlı Sınıf";
        tileSiniflar.ValueText = "0";

        lblAlgilananBaslik.Location = new Point(16, 146);
        lblAlgilananBaslik.Size = new Size(333, 20);
        lblAlgilananBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblAlgilananBaslik.ForeColor = VisionTheme.Cyan;
        lblAlgilananBaslik.UseMnemonic = false;
        lblAlgilananBaslik.Text = "ALGILANAN YÜZLER VE GÜVEN SKORU";

        lstAlgilananYuzler.Location = new Point(16, 170);
        lstAlgilananYuzler.Size = new Size(333, 140);
        lstAlgilananYuzler.BorderStyle = BorderStyle.None;
        lstAlgilananYuzler.BackColor = VisionTheme.InspectorBg;
        lstAlgilananYuzler.DrawMode = DrawMode.OwnerDrawFixed;
        lstAlgilananYuzler.ItemHeight = 44;
        lstAlgilananYuzler.IntegralHeight = false;
        lstAlgilananYuzler.DrawItem += LstAlgilananYuzler_DrawItem;
        lstAlgilananYuzler.SelectedIndexChanged += LstAlgilananYuzler_SelectedIndexChanged;

        lblEgitimBaslik.Location = new Point(16, 322);
        lblEgitimBaslik.Size = new Size(333, 20);
        lblEgitimBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblEgitimBaslik.ForeColor = VisionTheme.Emerald;
        lblEgitimBaslik.Text = "YENİ KİŞİ ÖRNEĞİ EKLE (EĞİTİM)";

        lblKisiEtiketi.Location = new Point(16, 354);
        lblKisiEtiketi.Size = new Size(82, 22);
        lblKisiEtiketi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblKisiEtiketi.ForeColor = VisionTheme.TextDim;
        lblKisiEtiketi.Text = "Etiket:";

        txtEtiket.Location = new Point(100, 348);
        txtEtiket.Size = new Size(249, 34);
        txtEtiket.PlaceholderText = "Örn: Utku veya Gonullu1";

        btnOrnekEkle.Variant = VisionBtnVariant.Emerald;
        btnOrnekEkle.Glyph = VisionBtnGlyph.Plus;
        btnOrnekEkle.Location = new Point(16, 392);
        btnOrnekEkle.Size = new Size(162, 36);
        btnOrnekEkle.Text = "Örnek Ekle";
        btnOrnekEkle.Click += BtnOrnekEkle_Click;

        btnVerileriSifirla.Variant = VisionBtnVariant.Rose;
        btnVerileriSifirla.Glyph = VisionBtnGlyph.Refresh;
        btnVerileriSifirla.Location = new Point(187, 392);
        btnVerileriSifirla.Size = new Size(162, 36);
        btnVerileriSifirla.Text = "Verileri Sıfırla";
        btnVerileriSifirla.Click += BtnVerileriSifirla_Click;

        lblSiniflarBaslik.Location = new Point(16, 442);
        lblSiniflarBaslik.Size = new Size(333, 20);
        lblSiniflarBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblSiniflarBaslik.ForeColor = VisionTheme.TextDim;
        lblSiniflarBaslik.Text = "YEREL VERİ SETİ SINIFLARI";

        lstSiniflar.Location = new Point(16, 466);
        lstSiniflar.Size = new Size(333, 220);
        lstSiniflar.BorderStyle = BorderStyle.FixedSingle;
        lstSiniflar.BackColor = VisionTheme.InputBg;
        lstSiniflar.ForeColor = VisionTheme.TextBright;
        lstSiniflar.Font = new Font("Segoe UI", 9.2F);
        lstSiniflar.IntegralHeight = false;

        // Left Edge-to-Edge Dark Vision Stage + Bottom Control Dock
        pnlStage.Dock = DockStyle.Fill;
        pnlStage.BackColor = VisionTheme.StageBg;
        pnlStage.Controls.Add(picGoruntu);
        pnlStage.Controls.Add(pnlCameraDock);

        picGoruntu.Dock = DockStyle.Fill;
        picGoruntu.BackColor = VisionTheme.StageBg;
        picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        picGoruntu.Paint += PicGoruntu_Paint;

        pnlCameraDock.Dock = DockStyle.Bottom;
        pnlCameraDock.Height = 64;
        pnlCameraDock.BackColor = VisionTheme.DockBg;
        pnlCameraDock.Padding = new Padding(14, 12, 14, 12);
        pnlCameraDock.Controls.AddRange(new Control[]
        {
            btnKameraBaslat, btnKameraDurdur, btnGoruntuSec, btnDemoTest, btnYuzuKaydet, lblStageStatus
        });
        pnlCameraDock.Resize += (_, _) =>
        {
            lblStageStatus.Left = btnYuzuKaydet.Right + 12;
            lblStageStatus.Width = Math.Max(60, pnlCameraDock.ClientSize.Width - lblStageStatus.Left - 12);
        };

        btnKameraBaslat.Variant = VisionBtnVariant.Emerald;
        btnKameraBaslat.Glyph = VisionBtnGlyph.Camera;
        btnKameraBaslat.Location = new Point(14, 14);
        btnKameraBaslat.Size = new Size(134, 36);
        btnKameraBaslat.Text = "Kamera Başlat";
        btnKameraBaslat.Click += BtnKameraBaslat_Click;

        btnKameraDurdur.Variant = VisionBtnVariant.Rose;
        btnKameraDurdur.Glyph = VisionBtnGlyph.Stop;
        btnKameraDurdur.Location = new Point(154, 14);
        btnKameraDurdur.Size = new Size(92, 36);
        btnKameraDurdur.Enabled = false;
        btnKameraDurdur.Text = "Durdur";
        btnKameraDurdur.Click += BtnKameraDurdur_Click;

        btnGoruntuSec.Variant = VisionBtnVariant.Cyan;
        btnGoruntuSec.Glyph = VisionBtnGlyph.Folder;
        btnGoruntuSec.Location = new Point(252, 14);
        btnGoruntuSec.Size = new Size(122, 36);
        btnGoruntuSec.Text = "Görüntü Seç";
        btnGoruntuSec.Click += BtnGoruntuSec_Click;

        btnDemoTest.Variant = VisionBtnVariant.Secondary;
        btnDemoTest.Glyph = VisionBtnGlyph.Sparkles;
        btnDemoTest.Location = new Point(380, 14);
        btnDemoTest.Size = new Size(116, 36);
        btnDemoTest.Text = "Demo Testi";
        btnDemoTest.Click += BtnDemoTest_Click;

        btnYuzuKaydet.Variant = VisionBtnVariant.Ghost;
        btnYuzuKaydet.Glyph = VisionBtnGlyph.Save;
        btnYuzuKaydet.Location = new Point(502, 14);
        btnYuzuKaydet.Size = new Size(122, 36);
        btnYuzuKaydet.Text = "Yüzü Kaydet";
        btnYuzuKaydet.Click += BtnYuzuKaydet_Click;

        lblStageStatus.Location = new Point(636, 14);
        lblStageStatus.Size = new Size(130, 36);
        lblStageStatus.Font = new Font("Consolas", 8.5F);
        lblStageStatus.ForeColor = VisionTheme.TextDim;
        lblStageStatus.TextAlign = ContentAlignment.MiddleRight;
        lblStageStatus.Text = "Yerel LBPH Aktif";

        // Timer
        cameraTimer.Interval = 33;
        cameraTimer.Tick += CameraTimer_Tick;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = VisionTheme.StageBg;
        ClientSize = new Size(1140, 700);
        MinimumSize = new Size(960, 580);
        Controls.Add(pnlStage);
        Controls.Add(pnlInspector);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Vision OS Biometric Lab";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlInspector.ResumeLayout(false);
        pnlStage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
        pnlCameraDock.ResumeLayout(false);
        ResumeLayout(false);
    }
}
