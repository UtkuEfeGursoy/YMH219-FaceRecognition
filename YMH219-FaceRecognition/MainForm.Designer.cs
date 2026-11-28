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

    private Panel pnlHeader = null!;
    private Label lblBaslik = null!;
    private Label lblEtikNot = null!;
    private AppleStatusBadge badgeDurum = null!;
    private Panel pnlHeaderBorder = null!;

    private SplitContainer splitAna = null!;
    private AppleCardPanel cardGoruntu = null!;
    private PictureBox picGoruntu = null!;
    private Panel pnlGoruntuButonlar = null!;
    private AppleButton btnKameraBaslat = null!;
    private AppleButton btnKameraDurdur = null!;
    private AppleButton btnGoruntuSec = null!;
    private AppleButton btnYuzuKaydet = null!;

    private AppleCardPanel cardInspector = null!;
    private Label lblAlgilananBaslik = null!;
    private ListBox lstAlgilananYuzler = null!;
    private Label lblEgitimBaslik = null!;
    private Label lblKisiEtiketi = null!;
    private TextBox txtEtiket = null!;
    private AppleButton btnOrnekEkle = null!;
    private AppleButton btnVeriSetiYenile = null!;
    private Label lblSiniflarBaslik = null!;
    private ListBox lstSiniflar = null!;

    private System.Windows.Forms.Timer cameraTimer = null!;
    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlHeader = new Panel();
        lblBaslik = new Label();
        lblEtikNot = new Label();
        badgeDurum = new AppleStatusBadge();
        pnlHeaderBorder = new Panel();

        splitAna = new SplitContainer();
        cardGoruntu = new AppleCardPanel();
        picGoruntu = new PictureBox();
        pnlGoruntuButonlar = new Panel();
        btnKameraBaslat = new AppleButton();
        btnKameraDurdur = new AppleButton();
        btnGoruntuSec = new AppleButton();
        btnYuzuKaydet = new AppleButton();

        cardInspector = new AppleCardPanel();
        lblAlgilananBaslik = new Label();
        lstAlgilananYuzler = new ListBox();
        lblEgitimBaslik = new Label();
        lblKisiEtiketi = new Label();
        txtEtiket = new TextBox();
        btnOrnekEkle = new AppleButton();
        btnVeriSetiYenile = new AppleButton();
        lblSiniflarBaslik = new Label();
        lstSiniflar = new ListBox();

        cameraTimer = new System.Windows.Forms.Timer(components);
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardGoruntu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        pnlGoruntuButonlar.SuspendLayout();
        cardInspector.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // Header
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.BackColor = AppleTheme.WindowBackground;
        pnlHeader.Size = new Size(1060, 74);
        pnlHeader.Padding = new Padding(16, 12, 16, 8);
        pnlHeader.Controls.Add(badgeDurum);
        pnlHeader.Controls.Add(lblBaslik);
        pnlHeader.Controls.Add(lblEtikNot);

        lblBaslik.Location = new Point(16, 12);
        lblBaslik.Size = new Size(460, 28);
        lblBaslik.Font = AppleTheme.FontTitle;
        lblBaslik.ForeColor = AppleTheme.TextPrimary;
        lblBaslik.Text = "OpenCV Yüz Algılama ve Tanıma";

        badgeDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        badgeDurum.Location = new Point(774, 12);
        badgeDurum.Size = new Size(270, 28);
        badgeDurum.Text = "Görüntü Bekleniyor";

        lblEtikNot.Location = new Point(16, 44);
        lblEtikNot.Size = new Size(1028, 20);
        lblEtikNot.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblEtikNot.Font = AppleTheme.FontCaption;
        lblEtikNot.ForeColor = AppleTheme.TextSecondary;
        lblEtikNot.Text = "Ders Kapsamı: Yalnızca yerel ve gönüllü örnek sınıflarla çalışır; izinsiz kimlik takibi veya gizli görüntü toplama yapmaz.";

        pnlHeaderBorder.Dock = DockStyle.Top;
        pnlHeaderBorder.Height = 1;
        pnlHeaderBorder.BackColor = AppleTheme.HairlineBorder;

        // SplitContainer
        splitAna.Dock = DockStyle.Fill;
        splitAna.Location = new Point(0, 75);
        splitAna.Size = new Size(1060, 580);
        splitAna.SplitterDistance = 700;
        splitAna.SplitterWidth = 14;
        splitAna.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.Padding = new Padding(16, 14, 0, 14);
        splitAna.Panel2.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel2.Padding = new Padding(0, 14, 16, 14);
        splitAna.Panel1.Controls.Add(cardGoruntu);
        splitAna.Panel2.Controls.Add(cardInspector);

        // Left Viewport Card (Photo Booth style)
        cardGoruntu.Dock = DockStyle.Fill;
        cardGoruntu.Padding = new Padding(14);
        cardGoruntu.Controls.Add(picGoruntu);
        cardGoruntu.Controls.Add(pnlGoruntuButonlar);

        picGoruntu.Dock = DockStyle.Fill;
        picGoruntu.BackColor = Color.FromArgb(28, 28, 30);
        picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        picGoruntu.Paint += PicGoruntu_Paint;

        pnlGoruntuButonlar.Dock = DockStyle.Bottom;
        pnlGoruntuButonlar.BackColor = AppleTheme.CardBackground;
        pnlGoruntuButonlar.Height = 52;
        pnlGoruntuButonlar.Padding = new Padding(0, 12, 0, 0);
        pnlGoruntuButonlar.Controls.AddRange(new Control[]
        {
            btnKameraBaslat, btnKameraDurdur, btnGoruntuSec, btnYuzuKaydet
        });

        btnKameraBaslat.Variant = AppleButtonVariant.Success;
        btnKameraBaslat.Location = new Point(0, 12);
        btnKameraBaslat.Size = new Size(146, 36);
        btnKameraBaslat.Text = "Kamera Başlat";
        btnKameraBaslat.Click += BtnKameraBaslat_Click;

        btnKameraDurdur.Variant = AppleButtonVariant.Destructive;
        btnKameraDurdur.Location = new Point(154, 12);
        btnKameraDurdur.Size = new Size(140, 36);
        btnKameraDurdur.Enabled = false;
        btnKameraDurdur.Text = "Kamera Durdur";
        btnKameraDurdur.Click += BtnKameraDurdur_Click;

        btnGoruntuSec.Variant = AppleButtonVariant.Primary;
        btnGoruntuSec.Location = new Point(302, 12);
        btnGoruntuSec.Size = new Size(140, 36);
        btnGoruntuSec.Text = "Görüntü Seç";
        btnGoruntuSec.Click += BtnGoruntuSec_Click;

        btnYuzuKaydet.Variant = AppleButtonVariant.Secondary;
        btnYuzuKaydet.Location = new Point(450, 12);
        btnYuzuKaydet.Size = new Size(176, 36);
        btnYuzuKaydet.Text = "Algılanan Yüzü Kaydet";
        btnYuzuKaydet.Click += BtnYuzuKaydet_Click;

        // Right Inspector Card
        cardInspector.Dock = DockStyle.Fill;
        cardInspector.Padding = new Padding(16);
        cardInspector.Resize += (_, _) =>
        {
            int innerW = Math.Max(200, cardInspector.ClientSize.Width - 32);
            lstAlgilananYuzler.Width = innerW;
            lstSiniflar.Width = innerW;
            txtEtiket.Width = Math.Max(100, innerW - 96);
            int halfW = (innerW - 10) / 2;
            btnOrnekEkle.Width = halfW;
            btnVeriSetiYenile.Left = 16 + halfW + 10;
            btnVeriSetiYenile.Width = halfW;
        };
        cardInspector.Controls.AddRange(new Control[]
        {
            lblAlgilananBaslik, lstAlgilananYuzler, lblEgitimBaslik, lblKisiEtiketi,
            txtEtiket, btnOrnekEkle, btnVeriSetiYenile, lblSiniflarBaslik, lstSiniflar
        });

        lblAlgilananBaslik.Location = new Point(16, 14);
        lblAlgilananBaslik.Size = new Size(300, 24);
        lblAlgilananBaslik.Font = AppleTheme.FontSection;
        lblAlgilananBaslik.ForeColor = AppleTheme.TextPrimary;
        lblAlgilananBaslik.Text = "Algılanan Yüzler ve Güven Skoru";

        lstAlgilananYuzler.Location = new Point(16, 44);
        lstAlgilananYuzler.Size = new Size(310, 125);
        lstAlgilananYuzler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lstAlgilananYuzler.BorderStyle = BorderStyle.FixedSingle;
        lstAlgilananYuzler.BackColor = AppleTheme.WindowBackground;
        lstAlgilananYuzler.ForeColor = AppleTheme.TextPrimary;
        lstAlgilananYuzler.Font = AppleTheme.FontBody;
        lstAlgilananYuzler.IntegralHeight = false;

        lblEgitimBaslik.Location = new Point(16, 184);
        lblEgitimBaslik.Size = new Size(300, 24);
        lblEgitimBaslik.Font = AppleTheme.FontSection;
        lblEgitimBaslik.ForeColor = AppleTheme.TextPrimary;
        lblEgitimBaslik.Text = "Yerel Örnek Ekle (Eğitim)";

        lblKisiEtiketi.Location = new Point(16, 214);
        lblKisiEtiketi.Size = new Size(92, 24);
        lblKisiEtiketi.Font = AppleTheme.FontBody;
        lblKisiEtiketi.ForeColor = AppleTheme.TextSecondary;
        lblKisiEtiketi.Text = "Kişi Etiketi:";

        txtEtiket.Location = new Point(112, 211);
        txtEtiket.Size = new Size(214, 26);
        txtEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtEtiket.Font = AppleTheme.FontBody;
        txtEtiket.PlaceholderText = "Örn: Utku veya Gonullu1";

        btnOrnekEkle.Variant = AppleButtonVariant.Primary;
        btnOrnekEkle.Location = new Point(16, 248);
        btnOrnekEkle.Size = new Size(150, 36);
        btnOrnekEkle.Text = "Örnek Ekle (Eğit)";
        btnOrnekEkle.Click += BtnOrnekEkle_Click;

        btnVeriSetiYenile.Variant = AppleButtonVariant.Secondary;
        btnVeriSetiYenile.Location = new Point(176, 248);
        btnVeriSetiYenile.Size = new Size(150, 36);
        btnVeriSetiYenile.Text = "Veri Setini Yenile";
        btnVeriSetiYenile.Click += BtnVeriSetiYenile_Click;

        lblSiniflarBaslik.Location = new Point(16, 300);
        lblSiniflarBaslik.Size = new Size(300, 24);
        lblSiniflarBaslik.Font = AppleTheme.FontSection;
        lblSiniflarBaslik.ForeColor = AppleTheme.TextPrimary;
        lblSiniflarBaslik.Text = "Kayıtlı Yerel Sınıflar (Dataset)";

        lstSiniflar.Location = new Point(16, 330);
        lstSiniflar.Size = new Size(310, 206);
        lstSiniflar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstSiniflar.BorderStyle = BorderStyle.FixedSingle;
        lstSiniflar.BackColor = AppleTheme.WindowBackground;
        lstSiniflar.ForeColor = AppleTheme.TextPrimary;
        lstSiniflar.Font = AppleTheme.FontBody;
        lstSiniflar.IntegralHeight = false;

        // Camera Timer (~25 FPS)
        cameraTimer.Interval = 40;
        cameraTimer.Tick += CameraTimer_Tick;

        // StatusStrip
        statusStrip1.BackColor = AppleTheme.WindowBackground;
        statusStrip1.ForeColor = AppleTheme.TextSecondary;
        statusStrip1.Items.Add(lblDurum);
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Hazır — Kamera başlatabilir veya görüntü dosyası seçebilirsiniz.";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppleTheme.WindowBackground;
        ClientSize = new Size(1060, 680);
        MinimumSize = new Size(940, 560);
        Controls.Add(splitAna);
        Controls.Add(pnlHeaderBorder);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip1);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — OpenCV Yüz Algılama ve Tanıma (Apple Inspector Mimarisi)";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlHeader.ResumeLayout(false);
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardGoruntu.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
        pnlGoruntuButonlar.ResumeLayout(false);
        cardInspector.ResumeLayout(false);
        cardInspector.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
