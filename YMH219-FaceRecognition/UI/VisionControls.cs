#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_FaceRecognition.UI;

/// <summary>
/// Darkroom Vision OS Stage ve Biyometrik Müfettiş renk paleti ile özel kontroller.
/// </summary>
public static class VisionTheme
{
    public static readonly Color StageBg = Color.FromArgb(9, 10, 15);          // #090A0F
    public static readonly Color DockBg = Color.FromArgb(16, 19, 28);          // #10131C
    public static readonly Color InspectorBg = Color.FromArgb(20, 23, 32);     // #141720
    public static readonly Color CardBg = Color.FromArgb(28, 32, 46);          // #1C202E
    public static readonly Color CardBorder = Color.FromArgb(42, 49, 70);      // #2A3146
    public static readonly Color InputBg = Color.FromArgb(14, 17, 25);         // #0E1119

    public static readonly Color Cyan = Color.FromArgb(6, 182, 212);
    public static readonly Color CyanSoft = Color.FromArgb(16, 62, 78);
    public static readonly Color Emerald = Color.FromArgb(16, 185, 129);
    public static readonly Color EmeraldSoft = Color.FromArgb(17, 68, 52);
    public static readonly Color Amber = Color.FromArgb(245, 158, 11);
    public static readonly Color Rose = Color.FromArgb(244, 63, 94);
    public static readonly Color RoseSoft = Color.FromArgb(84, 24, 42);

    public static readonly Color TextBright = Color.FromArgb(248, 250, 252);
    public static readonly Color TextDim = Color.FromArgb(148, 163, 184);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        GraphicsPath path = new();
        if (d <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public enum VisionBtnVariant
{
    Cyan,
    Emerald,
    Rose,
    Secondary,
    Ghost
}

public enum VisionBtnGlyph
{
    None,
    Camera,
    Stop,
    Folder,
    Sparkles,
    Save,
    Plus,
    Refresh
}

public class VisionButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public VisionBtnVariant Variant { get; set; } = VisionBtnVariant.Secondary;
    public VisionBtnGlyph Glyph { get; set; } = VisionBtnGlyph.None;

    public VisionButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(126, 36);
        Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? VisionTheme.DockBg);

        var (bg, hoverBg, border, fg) = Variant switch
        {
            VisionBtnVariant.Emerald => (VisionTheme.Emerald, Color.FromArgb(52, 211, 153), VisionTheme.Emerald, Color.FromArgb(9, 14, 22)),
            VisionBtnVariant.Cyan => (VisionTheme.Cyan, Color.FromArgb(34, 211, 238), VisionTheme.Cyan, Color.FromArgb(9, 14, 22)),
            VisionBtnVariant.Rose => (VisionTheme.RoseSoft, Color.FromArgb(118, 30, 52), VisionTheme.Rose, Color.FromArgb(254, 205, 211)),
            VisionBtnVariant.Ghost => (VisionTheme.InputBg, VisionTheme.CardBg, VisionTheme.CardBorder, VisionTheme.TextDim),
            _ => (VisionTheme.CardBg, Color.FromArgb(38, 44, 66), Color.FromArgb(62, 72, 102), VisionTheme.TextBright)
        };

        Color actualBg = !Enabled ? Color.FromArgb(20, 23, 33) : _pressed ? bg : _hovered ? hoverBg : bg;
        Color actualBorder = !Enabled ? VisionTheme.CardBorder : border;
        Color actualFg = !Enabled ? VisionTheme.TextMuted : fg;

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = VisionTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush fill = new(actualBg);
        using Pen pen = new(actualBorder, 1.1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        if (Glyph != VisionBtnGlyph.None)
        {
            DrawGlyph(g, Glyph, new Rectangle(10, (Height - 14) / 2, 14, 14), actualFg);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(27, 0, Width - 32, Height), actualFg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, actualFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private static void DrawGlyph(Graphics g, VisionBtnGlyph glyph, Rectangle r, Color col)
    {
        using Pen p = new(col, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using SolidBrush b = new(col);
        int x = r.X, y = r.Y, w = r.Width, h = r.Height;

        switch (glyph)
        {
            case VisionBtnGlyph.Camera:
                g.DrawRectangle(p, x + 1.5f, y + 3.5f, w - 3, h - 5);
                g.DrawEllipse(p, x + 5, y + 5.5f, 4, 4);
                break;
            case VisionBtnGlyph.Stop:
                g.FillRectangle(b, x + 2.5f, y + 2.5f, w - 5, h - 5);
                break;
            case VisionBtnGlyph.Folder:
                g.DrawPolygon(p, new[] { new PointF(x + 1.5f, y + 3), new PointF(x + 6, y + 3), new PointF(x + 7.5f, y + 4.5f), new PointF(x + w - 1.5f, y + 4.5f), new PointF(x + w - 1.5f, y + h - 2), new PointF(x + 1.5f, y + h - 2) });
                break;
            case VisionBtnGlyph.Sparkles:
                g.DrawLine(p, x + w / 2f, y + 2, x + w / 2f, y + h - 2);
                g.DrawLine(p, x + 2, y + h / 2f, x + w - 2, y + h / 2f);
                break;
            case VisionBtnGlyph.Save:
                g.DrawRectangle(p, x + 2, y + 2, w - 4, h - 4);
                g.FillRectangle(b, x + 4.5f, y + 2, 5, 4);
                break;
            case VisionBtnGlyph.Plus:
                g.DrawLine(p, x + w / 2f, y + 2, x + w / 2f, y + h - 2);
                g.DrawLine(p, x + 2, y + h / 2f, x + w - 2, y + h / 2f);
                break;
            case VisionBtnGlyph.Refresh:
                g.DrawArc(p, x + 2, y + 2, w - 4, h - 4, 30, 290);
                break;
        }
    }
}

public class VisionKpiBox : Control
{
    public string Caption { get; set; } = "Metrik";
    public string ValueText { get; set; } = "0";
    public Color AccentColor { get; set; } = VisionTheme.Cyan;

    public VisionKpiBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(160, 56);
    }

    public void UpdateMetric(string caption, string value)
    {
        Caption = caption;
        ValueText = value;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? VisionTheme.InspectorBg);

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = VisionTheme.CreateRoundedRect(rect, 9f);
        using SolidBrush bg = new(VisionTheme.CardBg);
        using Pen border = new(VisionTheme.CardBorder, 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);

        using GraphicsPath bar = VisionTheme.CreateRoundedRect(new RectangleF(8f, 10f, 3.5f, Height - 20f), 2f);
        using SolidBrush accent = new(AccentColor);
        g.FillPath(accent, bar);

        using Font capFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font valFont = new("Consolas", 14F, FontStyle.Bold);

        TextRenderer.DrawText(g, Caption.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), capFont, new Rectangle(18, 7, Width - 26, 16), VisionTheme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, ValueText, valFont, new Rectangle(18, 25, Width - 26, 24), VisionTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

public class VisionTextInput : Panel
{
    private readonly TextBox _inner = new();
    private bool _focused;

    public TextBox Inner => _inner;
    public string PlaceholderText
    {
        get => _inner.PlaceholderText;
        set => _inner.PlaceholderText = value;
    }

    [AllowNull]
    public override string Text
    {
        get => _inner.Text;
        set => _inner.Text = value ?? string.Empty;
    }

    public VisionTextInput()
    {
        Size = new Size(260, 34);
        Padding = new Padding(10, 7, 10, 5);
        BackColor = VisionTheme.CardBg;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _inner.BorderStyle = BorderStyle.None;
        _inner.Dock = DockStyle.Fill;
        _inner.BackColor = VisionTheme.InputBg;
        _inner.ForeColor = VisionTheme.TextBright;
        _inner.Font = new Font("Segoe UI", 9.5F);
        _inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _inner.TextChanged += (_, e) => OnTextChanged(e);
        Controls.Add(_inner);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? VisionTheme.InspectorBg);

        RectangleF rect = new(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = VisionTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush bg = new(VisionTheme.InputBg);
        using Pen pen = new(_focused ? VisionTheme.Cyan : VisionTheme.CardBorder, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(pen, path);
    }
}
