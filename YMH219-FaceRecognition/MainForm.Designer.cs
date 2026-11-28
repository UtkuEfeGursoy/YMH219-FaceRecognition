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

    private StudioHeaderBar headerBar = null!;
    private StudioFooterBar footerBar = null!;
    private Panel pnlWorkspace = null!;
    private SplitContainer splitAna = null!;

    // Left Viewport Card
    private StudioCard cardGoruntu = null!;
    private PictureBox picGoruntu = null!;
    private Panel pnlGoruntuButonlar = null!;
    private StudioButton btnKameraBaslat = null!;
    private StudioButton btnKameraDurdur = null!;
    private StudioButton btnGoruntuSec = null!;
    private StudioButton btnDemoTest = null!;
    private StudioButton btnYuzuKaydet = null!;

    // Right Inspector Column
    private Panel pnlInspectorCol = null!;
    private Panel pnlStats = null!;
    private StudioStatTile tileAlgilanan = null!;
    private StudioStatTile tileSiniflar = null!;
    private StudioCard cardInspector = null!;
    private Label lblAlgilananBaslik = null!;
    private ListBox lstAlgilananYuzler = null!;
    private Label lblEgitimBaslik = null!;
    private Label lblKisiEtiketi = null!;
    private StudioTextBox txtEtiket = null!;
    private StudioButton btnOrnekEkle = null!;
    private StudioButton btnVeriSetiYenile = null!;
    private Label lblSiniflarBaslik = null!;
    private ListBox lstSiniflar = null!;

    private System.Windows.Forms.Timer cameraTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerBar = new StudioHeaderBar();
        footerBar = new StudioFooterBar();
        pnlWorkspace = new Panel();
        splitAna = new SplitContainer();

        cardGoruntu = new StudioCard();
        picGoruntu = new PictureBox();
        pnlGoruntuButonlar = new Panel();
        btnKameraBaslat = new StudioButton();
        btnKameraDurdur = new StudioButton();
        btnGoruntuSec = new StudioButton();
        btnDemoTest = new StudioButton();
        btnYuzuKaydet = new StudioButton();

        pnlInspectorCol = new Panel();
        pnlStats = new Panel();
        tileAlgilanan = new StudioStatTile();
        tileSiniflar = new StudioStatTile();
        cardInspector = new StudioCard();
        lblAlgilananBaslik = new Label();
        lstAlgilananYuzler = new ListBox();
        lblEgitimBaslik = new Label();
        lblKisiEtiketi = new Label();
        txtEtiket = new StudioTextBox();
        btnOrnekEkle = new StudioButton();
        btnVeriSetiYenile = new StudioButton();
        lblSiniflarBaslik = new Label();
        lstSiniflar = new ListBox();

        cameraTimer = new System.Windows.Forms.Timer(components);

        pnlWorkspace.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardGoruntu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        pnlGoruntuButonlar.SuspendLayout();
        pnlInspectorCol.SuspendLayout();
        pnlStats.SuspendLayout();
        cardInspector.SuspendLayout();
        SuspendLayout();

        // Hero Header
        headerBar.IconKind = StudioIconKind.Vision;
        headerBar.IconAccent = StudioTheme.RoyalBlue;
        headerBar.Title = "OpenCV Vision Studio";
        headerBar.Subtitle = "Ders Kapsamı: Yerel Haar Cascade Yüz Algılama ve Gönüllü Örneklerle LBPH Tanıma";
        headerBar.BadgeText = "Model Hazır";

        // Workspace
        pnlWorkspace.Dock = DockStyle.Fill;
        pnlWorkspace.BackColor = StudioTheme.AppCanvas;
        pnlWorkspace.Padding = new Padding(18, 14, 18, 14);
        pnlWorkspace.Controls.Add(splitAna);

        splitAna.Dock = DockStyle.Fill;
        splitAna.BackColor = StudioTheme.AppCanvas;
        splitAna.SplitterDistance = 700;
        splitAna.SplitterWidth = 14;
        splitAna.Panel1.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel2.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel1.Controls.Add(cardGoruntu);
        splitAna.Panel2.Controls.Add(pnlInspectorCol);

        // Left Viewport Card
        cardGoruntu.Dock = DockStyle.Fill;
        cardGoruntu.Padding = new Padding(14);
        cardGoruntu.Controls.Add(picGoruntu);
        cardGoruntu.Controls.Add(pnlGoruntuButonlar);

        picGoruntu.Dock = DockStyle.Fill;
        picGoruntu.BackColor = Color.FromArgb(15, 23, 42);
        picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        picGoruntu.Paint += PicGoruntu_Paint;

        pnlGoruntuButonlar.Dock = DockStyle.Bottom;
        pnlGoruntuButonlar.BackColor = StudioTheme.CardSurface;
        pnlGoruntuButonlar.Height = 52;
        pnlGoruntuButonlar.Padding = new Padding(0, 12, 0, 0);
        pnlGoruntuButonlar.Controls.AddRange(new Control[]
        {
            btnKameraBaslat, btnKameraDurdur, btnGoruntuSec, btnDemoTest, btnYuzuKaydet
        });

        btnKameraBaslat.Variant = StudioButtonVariant.Success;
        btnKameraBaslat.Glyph = StudioGlyph.Camera;
        btnKameraBaslat.Location = new Point(0, 12);
        btnKameraBaslat.Size = new Size(140, 38);
        btnKameraBaslat.Text = "Kamera Başlat";
        btnKameraBaslat.Click += BtnKameraBaslat_Click;

        btnKameraDurdur.Variant = StudioButtonVariant.Destructive;
        btnKameraDurdur.Glyph = StudioGlyph.Stop;
        btnKameraDurdur.Location = new Point(148, 12);
        btnKameraDurdur.Size = new Size(102, 38);
        btnKameraDurdur.Enabled = false;
        btnKameraDurdur.Text = "Durdur";
        btnKameraDurdur.Click += BtnKameraDurdur_Click;

        btnGoruntuSec.Variant = StudioButtonVariant.Primary;
        btnGoruntuSec.Glyph = StudioGlyph.Folder;
        btnGoruntuSec.Location = new Point(258, 12);
        btnGoruntuSec.Size = new Size(126, 38);
        btnGoruntuSec.Text = "Görüntü Seç";
        btnGoruntuSec.Click += BtnGoruntuSec_Click;

        btnDemoTest.Variant = StudioButtonVariant.Secondary;
        btnDemoTest.Glyph = StudioGlyph.Sparkles;
        btnDemoTest.Location = new Point(392, 12);
        btnDemoTest.Size = new Size(126, 38);
        btnDemoTest.Text = "Demo Testi";
        btnDemoTest.Click += BtnDemoTest_Click;

        btnYuzuKaydet.Variant = StudioButtonVariant.Ghost;
        btnYuzuKaydet.Glyph = StudioGlyph.Save;
        btnYuzuKaydet.Location = new Point(526, 12);
        btnYuzuKaydet.Size = new Size(134, 38);
        btnYuzuKaydet.Text = "Yüzü Kaydet";
        btnYuzuKaydet.Click += BtnYuzuKaydet_Click;

        // Right Inspector Column
        pnlInspectorCol.Dock = DockStyle.Fill;
        pnlInspectorCol.BackColor = StudioTheme.AppCanvas;
        pnlInspectorCol.Controls.Add(cardInspector);
        pnlInspectorCol.Controls.Add(pnlStats);

        pnlStats.Dock = DockStyle.Top;
        pnlStats.BackColor = StudioTheme.AppCanvas;
        pnlStats.Height = 78;
        pnlStats.Padding = new Padding(0, 0, 0, 10);
        pnlStats.Controls.AddRange(new Control[] { tileAlgilanan, tileSiniflar });
        pnlStats.Resize += (_, _) =>
        {
            int w = pnlStats.ClientSize.Width;
            int half = (w - 10) / 2;
            tileAlgilanan.Width = half;
            tileSiniflar.Left = half + 10;
            tileSiniflar.Width = w - tileSiniflar.Left;
        };

        tileAlgilanan.Location = new Point(0, 0);
        tileAlgilanan.Size = new Size(175, 68);
        tileAlgilanan.AccentColor = StudioTheme.RoyalBlue;
        tileAlgilanan.Caption = "Algılanan Yüz";
        tileAlgilanan.ValueText = "0";

        tileSiniflar.Location = new Point(185, 0);
        tileSiniflar.Size = new Size(175, 68);
        tileSiniflar.AccentColor = StudioTheme.Emerald;
        tileSiniflar.Caption = "Kayıtlı Sınıf";
        tileSiniflar.ValueText = "0";

        cardInspector.Dock = DockStyle.Fill;
        cardInspector.Padding = new Padding(16);
        cardInspector.Controls.AddRange(new Control[]
        {
            lblAlgilananBaslik, lstAlgilananYuzler, lblEgitimBaslik, lblKisiEtiketi,
            txtEtiket, btnOrnekEkle, btnVeriSetiYenile, lblSiniflarBaslik, lstSiniflar
        });
        cardInspector.Resize += (_, _) =>
        {
            int innerW = Math.Max(220, cardInspector.ClientSize.Width - 32);
            lstAlgilananYuzler.Width = innerW;
            lstSiniflar.Width = innerW;
            txtEtiket.Left = 108;
            txtEtiket.Width = Math.Max(110, 16 + innerW - txtEtiket.Left);
            int halfW = (innerW - 10) / 2;
            btnOrnekEkle.Width = halfW;
            btnVeriSetiYenile.Left = 16 + halfW + 10;
            btnVeriSetiYenile.Width = innerW - halfW - 10;
            lstSiniflar.Height = Math.Max(80, cardInspector.ClientSize.Height - lstSiniflar.Top - 16);
        };

        lblAlgilananBaslik.Location = new Point(16, 14);
        lblAlgilananBaslik.Size = new Size(320, 24);
        lblAlgilananBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAlgilananBaslik.ForeColor = StudioTheme.TextPrimary;
        lblAlgilananBaslik.Text = "Algılanan Yüzler ve Güven Skoru";

        lstAlgilananYuzler.Location = new Point(16, 42);
        lstAlgilananYuzler.Size = new Size(340, 126);
        lstAlgilananYuzler.BorderStyle = BorderStyle.None;
        lstAlgilananYuzler.BackColor = StudioTheme.CardSurface;
        lstAlgilananYuzler.DrawMode = DrawMode.OwnerDrawFixed;
        lstAlgilananYuzler.ItemHeight = 44;
        lstAlgilananYuzler.IntegralHeight = false;
        lstAlgilananYuzler.DrawItem += LstAlgilananYuzler_DrawItem;

        lblEgitimBaslik.Location = new Point(16, 180);
        lblEgitimBaslik.Size = new Size(320, 24);
        lblEgitimBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEgitimBaslik.ForeColor = StudioTheme.TextPrimary;
        lblEgitimBaslik.Text = "Yerel Örnek Ekle (Eğitim)";

        lblKisiEtiketi.Location = new Point(16, 218);
        lblKisiEtiketi.Size = new Size(88, 22);
        lblKisiEtiketi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKisiEtiketi.ForeColor = StudioTheme.TextSecondary;
        lblKisiEtiketi.Text = "Kişi Etiketi";

        txtEtiket.Location = new Point(108, 210);
        txtEtiket.Size = new Size(248, 38);
        txtEtiket.PlaceholderText = "Örn: Utku veya Gonullu1";

        btnOrnekEkle.Variant = StudioButtonVariant.Primary;
        btnOrnekEkle.Glyph = StudioGlyph.Plus;
        btnOrnekEkle.Location = new Point(16, 258);
        btnOrnekEkle.Size = new Size(165, 38);
        btnOrnekEkle.Text = "Örnek Ekle";
        btnOrnekEkle.Click += BtnOrnekEkle_Click;

        btnVeriSetiYenile.Variant = StudioButtonVariant.Secondary;
        btnVeriSetiYenile.Glyph = StudioGlyph.Refresh;
        btnVeriSetiYenile.Location = new Point(191, 258);
        btnVeriSetiYenile.Size = new Size(165, 38);
        btnVeriSetiYenile.Text = "Veri Setini Yenile";
        btnVeriSetiYenile.Click += BtnVeriSetiYenile_Click;

        lblSiniflarBaslik.Location = new Point(16, 310);
        lblSiniflarBaslik.Size = new Size(320, 24);
        lblSiniflarBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSiniflarBaslik.ForeColor = StudioTheme.TextPrimary;
        lblSiniflarBaslik.Text = "Kayıtlı Yerel Sınıflar (Dataset)";

        lstSiniflar.Location = new Point(16, 338);
        lstSiniflar.Size = new Size(340, 148);
        lstSiniflar.BorderStyle = BorderStyle.FixedSingle;
        lstSiniflar.BackColor = StudioTheme.InputSurface;
        lstSiniflar.ForeColor = StudioTheme.TextPrimary;
        lstSiniflar.Font = new Font("Segoe UI", 9.5F);
        lstSiniflar.IntegralHeight = false;

        // Timer
        cameraTimer.Interval = 40;
        cameraTimer.Tick += CameraTimer_Tick;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudioTheme.AppCanvas;
        ClientSize = new Size(1140, 710);
        MinimumSize = new Size(980, 600);
        Controls.Add(pnlWorkspace);
        Controls.Add(footerBar);
        Controls.Add(headerBar);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — OpenCV Vision Studio";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlWorkspace.ResumeLayout(false);
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardGoruntu.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
        pnlGoruntuButonlar.ResumeLayout(false);
        pnlInspectorCol.ResumeLayout(false);
        pnlStats.ResumeLayout(false);
        cardInspector.ResumeLayout(false);
        ResumeLayout(false);
    }
}
