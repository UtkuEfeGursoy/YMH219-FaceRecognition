#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_FaceRecognition.UI;

public static class StudioTheme
{
    public static readonly Color HeaderDarkTop = Color.FromArgb(15, 23, 42);
    public static readonly Color HeaderDarkBottom = Color.FromArgb(30, 41, 59);
    public static readonly Color HeaderText = Color.FromArgb(248, 250, 252);
    public static readonly Color HeaderSubText = Color.FromArgb(148, 163, 184);

    public static readonly Color AppCanvas = Color.FromArgb(241, 245, 249);
    public static readonly Color CardSurface = Color.FromArgb(255, 255, 255);
    public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);
    public static readonly Color CardShadow = Color.FromArgb(14, 15, 23, 42);

    public static readonly Color InputSurface = Color.FromArgb(248, 250, 252);
    public static readonly Color InputBorder = Color.FromArgb(203, 213, 225);
    public static readonly Color InputFocusHalo = Color.FromArgb(219, 234, 254);

    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    public static readonly Color RoyalBlue = Color.FromArgb(37, 99, 235);
    public static readonly Color RoyalBlueHover = Color.FromArgb(29, 78, 216);
    public static readonly Color RoyalBlueSoft = Color.FromArgb(219, 234, 254);

    public static readonly Color Emerald = Color.FromArgb(5, 150, 105);
    public static readonly Color EmeraldHover = Color.FromArgb(4, 120, 87);
    public static readonly Color EmeraldSoft = Color.FromArgb(209, 250, 229);

    public static readonly Color Rose = Color.FromArgb(220, 38, 38);
    public static readonly Color RoseHover = Color.FromArgb(185, 28, 28);
    public static readonly Color RoseSoft = Color.FromArgb(254, 226, 226);

    public static readonly Color Amber = Color.FromArgb(217, 119, 6);
    public static readonly Color AmberSoft = Color.FromArgb(254, 243, 199);

    public static readonly Color Violet = Color.FromArgb(124, 58, 237);
    public static readonly Color VioletSoft = Color.FromArgb(237, 233, 254);

    public static readonly Color NeutralFill = Color.FromArgb(226, 232, 240);
    public static readonly Color NeutralFillHover = Color.FromArgb(203, 213, 225);

    public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        if (d <= 0.5f)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void DrawVectorGlyph(Graphics g, StudioGlyph glyph, RectangleF rect, Color color)
    {
        if (glyph == StudioGlyph.None) return;

        using Pen pen = new(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using SolidBrush brush = new(color);

        float cx = rect.X + rect.Width / 2f;
        float cy = rect.Y + rect.Height / 2f;
        float r = Math.Min(rect.Width, rect.Height) * 0.38f;

        switch (glyph)
        {
            case StudioGlyph.Plus:
                g.DrawLine(pen, cx - r, cy, cx + r, cy);
                g.DrawLine(pen, cx, cy - r, cx, cy + r);
                break;
            case StudioGlyph.Trash:
                g.DrawLine(pen, cx - r, cy - r * 0.6f, cx + r, cy - r * 0.6f);
                g.DrawLine(pen, cx - r * 0.4f, cy - r, cx + r * 0.4f, cy - r);
                g.DrawRectangle(pen, cx - r * 0.7f, cy - r * 0.5f, r * 1.4f, r * 1.4f);
                break;
            case StudioGlyph.Save:
                g.DrawRectangle(pen, cx - r, cy - r, r * 2f, r * 2f);
                g.DrawRectangle(pen, cx - r * 0.55f, cy - r, r * 1.1f, r * 0.7f);
                g.DrawRectangle(pen, cx - r * 0.55f, cy + r * 0.15f, r * 1.1f, r * 0.85f);
                break;
            case StudioGlyph.Export:
                g.DrawLine(pen, cx, cy + r * 0.5f, cx, cy - r);
                g.DrawLine(pen, cx - r * 0.55f, cy - r * 0.45f, cx, cy - r);
                g.DrawLine(pen, cx + r * 0.55f, cy - r * 0.45f, cx, cy - r);
                g.DrawLine(pen, cx - r, cy + r * 0.85f, cx + r, cy + r * 0.85f);
                break;
            case StudioGlyph.Folder:
                g.DrawLines(pen, new[]
                {
                    new PointF(cx - r, cy - r * 0.7f),
                    new PointF(cx - r * 0.2f, cy - r * 0.7f),
                    new PointF(cx, cy - r * 0.4f),
                    new PointF(cx + r, cy - r * 0.4f),
                    new PointF(cx + r, cy + r * 0.8f),
                    new PointF(cx - r, cy + r * 0.8f),
                    new PointF(cx - r, cy - r * 0.7f)
                });
                break;
            case StudioGlyph.Refresh:
                g.DrawArc(pen, cx - r, cy - r, r * 2f, r * 2f, 35, 285);
                g.DrawLine(pen, cx + r * 0.35f, cy - r * 0.9f, cx + r * 0.95f, cy - r * 0.7f);
                g.DrawLine(pen, cx + r * 0.95f, cy - r * 0.7f, cx + r * 0.55f, cy - r * 0.2f);
                break;
            case StudioGlyph.Filter:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(cx - r, cy - r * 0.75f),
                    new PointF(cx + r, cy - r * 0.75f),
                    new PointF(cx + r * 0.25f, cy + r * 0.1f),
                    new PointF(cx + r * 0.25f, cy + r * 0.85f),
                    new PointF(cx - r * 0.25f, cy + r * 0.6f),
                    new PointF(cx - r * 0.25f, cy + r * 0.1f)
                });
                break;
            case StudioGlyph.Play:
                g.FillPolygon(brush, new[]
                {
                    new PointF(cx - r * 0.6f, cy - r * 0.85f),
                    new PointF(cx + r * 0.9f, cy),
                    new PointF(cx - r * 0.6f, cy + r * 0.85f)
                });
                break;
            case StudioGlyph.Pause:
                g.FillRectangle(brush, cx - r * 0.75f, cy - r * 0.8f, r * 0.5f, r * 1.6f);
                g.FillRectangle(brush, cx + r * 0.25f, cy - r * 0.8f, r * 0.5f, r * 1.6f);
                break;
            case StudioGlyph.Stop:
                g.FillRectangle(brush, cx - r * 0.75f, cy - r * 0.75f, r * 1.5f, r * 1.5f);
                break;
            case StudioGlyph.Send:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(cx - r, cy - r * 0.75f),
                    new PointF(cx + r, cy),
                    new PointF(cx - r, cy + r * 0.75f),
                    new PointF(cx - r * 0.45f, cy)
                });
                break;
            case StudioGlyph.Link:
                g.DrawEllipse(pen, cx - r * 0.9f, cy - r * 0.45f, r * 1.1f, r * 0.9f);
                g.DrawEllipse(pen, cx - r * 0.2f, cy - r * 0.45f, r * 1.1f, r * 0.9f);
                break;
            case StudioGlyph.Unlink:
                g.DrawLine(pen, cx - r * 0.8f, cy - r * 0.8f, cx + r * 0.8f, cy + r * 0.8f);
                g.DrawLine(pen, cx + r * 0.8f, cy - r * 0.8f, cx - r * 0.8f, cy + r * 0.8f);
                break;
            case StudioGlyph.Camera:
                g.DrawRectangle(pen, cx - r, cy - r * 0.55f, r * 2f, r * 1.3f);
                g.DrawEllipse(pen, cx - r * 0.42f, cy - r * 0.3f, r * 0.84f, r * 0.84f);
                break;
            case StudioGlyph.Sparkles:
                g.DrawLine(pen, cx, cy - r, cx, cy + r);
                g.DrawLine(pen, cx - r, cy, cx + r, cy);
                g.DrawLine(pen, cx - r * 0.55f, cy - r * 0.55f, cx + r * 0.55f, cy + r * 0.55f);
                g.DrawLine(pen, cx + r * 0.55f, cy - r * 0.55f, cx - r * 0.55f, cy + r * 0.55f);
                break;
        }
    }
}

public enum StudioIconKind { Notes, Game, Keyboard, Chat, Voice, Vision }
public enum StudioButtonVariant { Primary, Secondary, Success, Destructive, Ghost }
public enum StudioGlyph { None, Plus, Trash, Save, Export, Folder, Play, Pause, Stop, Refresh, Send, Link, Unlink, Camera, Sparkles, Filter }

public class StudioHeaderBar : Control
{
    public StudioIconKind IconKind { get; set; } = StudioIconKind.Notes;
    public string Title { get; set; } = "Studio App";
    public string Subtitle { get; set; } = string.Empty;
    public string BadgeText { get; set; } = "Hazır";
    public Color BadgeBackColor { get; set; } = StudioTheme.EmeraldSoft;
    public Color BadgeForeColor { get; set; } = StudioTheme.EmeraldHover;
    public Color BadgeDotColor { get; set; } = StudioTheme.Emerald;
    public Color IconAccent { get; set; } = StudioTheme.RoyalBlue;

    public StudioHeaderBar()
    {
        Dock = DockStyle.Top;
        Height = 70;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void SetBadge(string text, Color bg, Color fg, Color dot)
    {
        BadgeText = text;
        BadgeBackColor = bg;
        BadgeForeColor = fg;
        BadgeDotColor = dot;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using LinearGradientBrush bg = new(ClientRectangle, StudioTheme.HeaderDarkTop, StudioTheme.HeaderDarkBottom, LinearGradientMode.Horizontal);
        g.FillRectangle(bg, ClientRectangle);

        // App squircle icon (42x42)
        RectangleF iconRect = new(20, 14, 42, 42);
        using GraphicsPath iconPath = StudioTheme.CreateRoundedRect(iconRect, 11f);
        using SolidBrush iconBg = new(IconAccent);
        g.FillPath(iconBg, iconPath);
        DrawAppIcon(g, iconRect);

        // Badge width calculation
        using Font badgeFont = new("Segoe UI", 9F, FontStyle.Bold);
        Size badgeSize = TextRenderer.MeasureText(BadgeText, badgeFont);
        int pillW = Math.Clamp(badgeSize.Width + 36, 110, 320);
        int pillH = 30;
        RectangleF pillRect = new(Width - pillW - 20, (Height - pillH) / 2f, pillW, pillH);

        using GraphicsPath pillPath = StudioTheme.CreateRoundedRect(pillRect, pillH / 2f);
        using SolidBrush pillBrush = new(BadgeBackColor);
        g.FillPath(pillBrush, pillPath);

        using SolidBrush dotBrush = new(BadgeDotColor);
        g.FillEllipse(dotBrush, pillRect.X + 12, pillRect.Y + (pillH - 8) / 2f, 8, 8);

        TextRenderer.DrawText(
            g,
            BadgeText,
            badgeFont,
            new Rectangle((int)pillRect.X + 25, (int)pillRect.Y, pillW - 32, pillH),
            BadgeForeColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        // Title & subtitle
        int textX = 76;
        int maxTextW = Math.Max(100, (int)pillRect.X - textX - 16);
        using Font titleFont = new("Segoe UI", 13.5F, FontStyle.Bold);
        using Font subFont = new("Segoe UI", 9F, FontStyle.Regular);

        TextRenderer.DrawText(g, Title, titleFont, new Rectangle(textX, 10, maxTextW, 29), StudioTheme.HeaderText, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, Subtitle, subFont, new Rectangle(textX, 40, maxTextW, 20), StudioTheme.HeaderSubText, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        using Pen bottomBorder = new(Color.FromArgb(51, 65, 85), 1f);
        g.DrawLine(bottomBorder, 0, Height - 1, Width, Height - 1);
    }

    private void DrawAppIcon(Graphics g, RectangleF rect)
    {
        using Pen p = new(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        float cx = rect.X + rect.Width / 2f;
        float cy = rect.Y + rect.Height / 2f;

        switch (IconKind)
        {
            case StudioIconKind.Notes:
                g.DrawRectangle(p, cx - 8, cy - 10, 16, 20);
                g.DrawLine(p, cx - 4, cy - 4, cx + 4, cy - 4);
                g.DrawLine(p, cx - 4, cy + 1, cx + 4, cy + 1);
                g.DrawLine(p, cx - 4, cy + 6, cx + 1, cy + 6);
                break;
            case StudioIconKind.Game:
                g.DrawEllipse(p, cx - 10, cy - 8, 20, 16);
                g.DrawEllipse(Pens.White, cx + 2, cy - 4, 4, 4);
                g.DrawLine(p, cx + 10, cy, cx + 14, cy + 2);
                break;
            case StudioIconKind.Keyboard:
                g.DrawRectangle(p, cx - 11, cy - 7, 22, 14);
                g.DrawLine(p, cx - 6, cy + 3, cx + 6, cy + 3);
                g.DrawLine(p, cx - 7, cy - 2, cx - 4, cy - 2);
                g.DrawLine(p, cx - 1, cy - 2, cx + 2, cy - 2);
                g.DrawLine(p, cx + 5, cy - 2, cx + 7, cy - 2);
                break;
            case StudioIconKind.Chat:
                g.DrawEllipse(p, cx - 10, cy - 9, 20, 15);
                g.DrawLine(p, cx - 5, cy + 6, cx - 9, cy + 10);
                break;
            case StudioIconKind.Voice:
                g.DrawLine(p, cx - 8, cy - 3, cx - 8, cy + 3);
                g.DrawLine(p, cx - 3, cy - 8, cx - 3, cy + 8);
                g.DrawLine(p, cx + 2, cy - 5, cx + 2, cy + 5);
                g.DrawLine(p, cx + 7, cy - 9, cx + 7, cy + 9);
                break;
            case StudioIconKind.Vision:
                g.DrawEllipse(p, cx - 6, cy - 6, 12, 12);
                g.DrawLine(p, cx - 10, cy - 10, cx - 5, cy - 10);
                g.DrawLine(p, cx - 10, cy - 10, cx - 10, cy - 5);
                g.DrawLine(p, cx + 5, cy - 10, cx + 10, cy - 10);
                g.DrawLine(p, cx + 10, cy - 10, cx + 10, cy - 5);
                g.DrawLine(p, cx - 10, cy + 5, cx - 10, cy + 10);
                g.DrawLine(p, cx - 10, cy + 10, cx - 5, cy + 10);
                g.DrawLine(p, cx + 5, cy + 10, cx + 10, cy + 10);
                g.DrawLine(p, cx + 10, cy + 5, cx + 10, cy + 10);
                break;
        }
    }
}

public class StudioCard : Panel
{
    public int CornerRadius { get; set; } = 14;
    public Color SurfaceColor { get; set; } = StudioTheme.CardSurface;
    public Color BorderColor { get; set; } = StudioTheme.CardBorder;

    public StudioCard()
    {
        BackColor = SurfaceColor;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? StudioTheme.AppCanvas);

        if (Width < 6 || Height < 6) return;

        RectangleF shadowRect = new(1f, 3f, Width - 3f, Height - 4f);
        using GraphicsPath shadowPath = StudioTheme.CreateRoundedRect(shadowRect, CornerRadius);
        using SolidBrush shadowBrush = new(StudioTheme.CardShadow);
        g.FillPath(shadowBrush, shadowPath);

        RectangleF cardRect = new(0.5f, 0.5f, Width - 2f, Height - 3.5f);
        using GraphicsPath cardPath = StudioTheme.CreateRoundedRect(cardRect, CornerRadius);
        using SolidBrush bgBrush = new(SurfaceColor);
        using Pen borderPen = new(BorderColor, 1f);
        g.FillPath(bgBrush, cardPath);
        g.DrawPath(borderPen, cardPath);
    }
}

public class StudioStatTile : Control
{
    public string Caption { get; set; } = "METRİK";
    public string ValueText { get; set; } = "0";
    public Color AccentColor { get; set; } = StudioTheme.RoyalBlue;

    public StudioStatTile()
    {
        Size = new Size(180, 68);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void UpdateMetric(string caption, string valueText)
    {
        Caption = caption;
        ValueText = valueText;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? StudioTheme.AppCanvas);

        RectangleF cardRect = new(0.5f, 0.5f, Width - 1.5f, Height - 2.5f);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(cardRect, 12f);
        using SolidBrush bg = new(StudioTheme.CardSurface);
        using Pen border = new(StudioTheme.CardBorder, 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);

        RectangleF barRect = new(10f, 12f, 4f, Height - 26f);
        using GraphicsPath barPath = StudioTheme.CreateRoundedRect(barRect, 2f);
        using SolidBrush barBrush = new(AccentColor);
        g.FillPath(barBrush, barPath);

        using Font capFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font valFont = new("Segoe UI", 14.5F, FontStyle.Bold);

        TextRenderer.DrawText(g, Caption.ToUpperInvariant(), capFont, new Rectangle(22, 10, Width - 30, 18), StudioTheme.TextMuted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, ValueText, valFont, new Rectangle(22, 28, Width - 30, 30), StudioTheme.TextPrimary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public class StudioButton : Button
{
    private bool _hovered;
    private bool _pressed;

    public StudioButtonVariant Variant { get; set; } = StudioButtonVariant.Primary;
    public StudioGlyph Glyph { get; set; } = StudioGlyph.None;
    public int CornerRadius { get; set; } = 10;

    public StudioButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        Size = new Size(128, 38);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
    protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? StudioTheme.CardSurface);

        var (fill, text, border) = !Enabled
            ? (StudioTheme.NeutralFill, StudioTheme.TextMuted, (Color?)null)
            : Variant switch
            {
                StudioButtonVariant.Primary => (_pressed || _hovered ? StudioTheme.RoyalBlueHover : StudioTheme.RoyalBlue, Color.White, (Color?)null),
                StudioButtonVariant.Success => (_pressed || _hovered ? StudioTheme.EmeraldHover : StudioTheme.Emerald, Color.White, (Color?)null),
                StudioButtonVariant.Destructive => (_pressed || _hovered ? StudioTheme.RoseHover : StudioTheme.Rose, Color.White, (Color?)null),
                StudioButtonVariant.Ghost => (_pressed || _hovered ? StudioTheme.NeutralFill : Color.Transparent, StudioTheme.TextPrimary, (Color?)StudioTheme.CardBorder),
                _ => (_pressed || _hovered ? StudioTheme.NeutralFillHover : StudioTheme.NeutralFill, StudioTheme.TextPrimary, (Color?)StudioTheme.CardBorder)
            };

        RectangleF rect = new(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(rect, CornerRadius);
        using SolidBrush bgBrush = new(fill);
        g.FillPath(bgBrush, path);

        if (border.HasValue)
        {
            using Pen borderPen = new(border.Value, 1f);
            g.DrawPath(borderPen, path);
        }

        if (Glyph == StudioGlyph.None || string.IsNullOrWhiteSpace(Text))
        {
            if (Glyph != StudioGlyph.None)
            {
                StudioTheme.DrawVectorGlyph(g, Glyph, new RectangleF((Width - 14) / 2f, (Height - 14) / 2f, 14, 14), text);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            return;
        }

        Size txtSize = TextRenderer.MeasureText(Text, Font);
        int totalW = Math.Min(Width - 16, 18 + txtSize.Width);
        int startX = (Width - totalW) / 2;
        StudioTheme.DrawVectorGlyph(g, Glyph, new RectangleF(startX, (Height - 14) / 2f, 14, 14), text);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(startX + 18, 0, Math.Max(10, Width - startX - 24), Height), text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public class StudioTextBox : Panel
{
    public TextBox Inner { get; } = new();
    private bool _focused;

    [Browsable(false)]
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override string Text
    {
        get => Inner.Text;
        set => Inner.Text = value ?? string.Empty;
    }

    public string PlaceholderText
    {
        get => Inner.PlaceholderText;
        set => Inner.PlaceholderText = value;
    }

    public Font InputFont
    {
        get => Inner.Font;
        set => Inner.Font = value;
    }

    public event EventHandler? InputTextChanged;
    public event KeyEventHandler? InputKeyDown;

    public StudioTextBox()
    {
        Height = 38;
        Padding = new Padding(12, 9, 12, 7);
        BackColor = StudioTheme.InputSurface;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        Inner.BorderStyle = BorderStyle.None;
        Inner.Dock = DockStyle.Fill;
        Inner.BackColor = StudioTheme.InputSurface;
        Inner.ForeColor = StudioTheme.TextPrimary;
        Inner.Font = new Font("Segoe UI", 9.5F);
        Inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        Inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        Inner.TextChanged += (s, e) => InputTextChanged?.Invoke(this, e);
        Inner.KeyDown += (s, e) => InputKeyDown?.Invoke(this, e);
        Controls.Add(Inner);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Inner.Enabled = Enabled;
        Color bg = Enabled ? StudioTheme.InputSurface : StudioTheme.AppCanvas;
        BackColor = bg;
        Inner.BackColor = bg;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? StudioTheme.CardSurface);

        if (_focused)
        {
            using GraphicsPath halo = StudioTheme.CreateRoundedRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 11f);
            using Pen haloPen = new(StudioTheme.InputFocusHalo, 3f);
            g.DrawPath(haloPen, halo);
        }

        RectangleF rect = new(1.5f, 1.5f, Width - 3.5f, Height - 3.5f);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(rect, 9f);
        using SolidBrush bg = new(Enabled ? StudioTheme.InputSurface : StudioTheme.AppCanvas);
        using Pen border = new(_focused ? StudioTheme.RoyalBlue : StudioTheme.InputBorder, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);
    }
}

public class StudioRichBox : Panel
{
    public RichTextBox Inner { get; } = new();
    private bool _focused;

    public StudioRichBox()
    {
        Padding = new Padding(12);
        BackColor = StudioTheme.InputSurface;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        Inner.BorderStyle = BorderStyle.None;
        Inner.Dock = DockStyle.Fill;
        Inner.BackColor = StudioTheme.InputSurface;
        Inner.ForeColor = StudioTheme.TextPrimary;
        Inner.Font = new Font("Segoe UI", 10.5F);
        Inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        Inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        Controls.Add(Inner);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? StudioTheme.CardSurface);

        RectangleF rect = new(1f, 1f, Width - 2.5f, Height - 2.5f);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(rect, 10f);
        using SolidBrush bg = new(Inner.BackColor);
        using Pen border = new(_focused ? StudioTheme.RoyalBlue : StudioTheme.CardBorder, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);
    }
}

public class StudioFooterBar : Control
{
    public string StatusText { get; set; } = "Hazır";
    public string RightText { get; set; } = string.Empty;
    public Color DotColor { get; set; } = StudioTheme.Emerald;

    public StudioFooterBar()
    {
        Dock = DockStyle.Bottom;
        Height = 32;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void SetStatus(string status, string? right = null, Color? dotColor = null)
    {
        StatusText = status;
        if (right is not null) RightText = right;
        if (dotColor.HasValue) DotColor = dotColor.Value;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(StudioTheme.CardSurface);
        g.FillRectangle(bg, ClientRectangle);

        using Pen topBorder = new(StudioTheme.CardBorder, 1f);
        g.DrawLine(topBorder, 0, 0, Width, 0);

        using SolidBrush dot = new(DotColor);
        g.FillEllipse(dot, 20, (Height - 8) / 2f, 8, 8);

        using Font f = new("Segoe UI", 8.5F, FontStyle.Regular);
        int rightW = string.IsNullOrWhiteSpace(RightText) ? 0 : TextRenderer.MeasureText(RightText, f).Width + 24;

        TextRenderer.DrawText(g, StatusText, f, new Rectangle(36, 0, Math.Max(80, Width - rightW - 52), Height), StudioTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        if (rightW > 0)
        {
            TextRenderer.DrawText(g, RightText, f, new Rectangle(Width - rightW - 16, 0, rightW, Height), StudioTheme.TextMuted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
