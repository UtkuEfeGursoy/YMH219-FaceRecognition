#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_FaceRecognition.UI;

public static class AppleTheme
{
    public static readonly Color WindowBackground = Color.FromArgb(245, 245, 247);
    public static readonly Color SidebarBackground = Color.FromArgb(242, 242, 247);
    public static readonly Color CardBackground = Color.FromArgb(255, 255, 255);
    public static readonly Color HairlineBorder = Color.FromArgb(229, 229, 234);
    public static readonly Color TextPrimary = Color.FromArgb(29, 29, 31);
    public static readonly Color TextSecondary = Color.FromArgb(110, 110, 115);

    public static readonly Color SystemBlue = Color.FromArgb(0, 122, 255);
    public static readonly Color SystemBlueHover = Color.FromArgb(0, 102, 214);
    public static readonly Color SystemBlueBg = Color.FromArgb(229, 241, 255);

    public static readonly Color SystemGreen = Color.FromArgb(36, 138, 61);
    public static readonly Color SystemGreenHover = Color.FromArgb(26, 118, 49);
    public static readonly Color SystemGreenDot = Color.FromArgb(52, 199, 89);
    public static readonly Color SystemGreenBg = Color.FromArgb(228, 247, 232);

    public static readonly Color SystemRed = Color.FromArgb(255, 59, 48);
    public static readonly Color SystemRedHover = Color.FromArgb(215, 0, 21);
    public static readonly Color SystemRedBg = Color.FromArgb(255, 235, 234);

    public static readonly Color NeutralFill = Color.FromArgb(229, 229, 234);
    public static readonly Color NeutralFillHover = Color.FromArgb(209, 209, 214);

    public static Font FontTitle => new("Segoe UI", 13F, FontStyle.Bold);
    public static Font FontSection => new("Segoe UI", 10F, FontStyle.Bold);
    public static Font FontBody => new("Segoe UI", 9.5F, FontStyle.Regular);
    public static Font FontCaption => new("Segoe UI", 8.5F, FontStyle.Regular);

    public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        if (d <= 0.5f) { path.AddRectangle(bounds); return path; }
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public enum AppleButtonVariant { Primary, Secondary, Destructive, Success }

public class AppleButton : Button
{
    private bool _hovered;
    private bool _pressed;
    public AppleButtonVariant Variant { get; set; } = AppleButtonVariant.Primary;
    public int CornerRadius { get; set; } = 8;

    public AppleButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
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
        g.Clear(Parent?.BackColor ?? AppleTheme.WindowBackground);

        var (fill, text, border) = !Enabled
            ? (AppleTheme.NeutralFill, AppleTheme.TextSecondary, (Color?)null)
            : Variant switch
            {
                AppleButtonVariant.Primary => (_pressed || _hovered ? AppleTheme.SystemBlueHover : AppleTheme.SystemBlue, Color.White, (Color?)null),
                AppleButtonVariant.Destructive => (_pressed || _hovered ? AppleTheme.SystemRedHover : AppleTheme.SystemRed, Color.White, (Color?)null),
                AppleButtonVariant.Success => (_pressed || _hovered ? AppleTheme.SystemGreenHover : AppleTheme.SystemGreen, Color.White, (Color?)null),
                _ => (_pressed || _hovered ? AppleTheme.NeutralFillHover : AppleTheme.NeutralFill, AppleTheme.TextPrimary, (Color?)AppleTheme.HairlineBorder)
            };

        RectangleF rect = new(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using GraphicsPath path = AppleTheme.CreateRoundedRect(rect, CornerRadius);
        using SolidBrush bgBrush = new(fill);
        g.FillPath(bgBrush, path);
        if (border.HasValue) { using Pen pen = new(border.Value, 1f); g.DrawPath(pen, path); }
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public class AppleCardPanel : Panel
{
    public int CornerRadius { get; set; } = 12;
    public AppleCardPanel()
    {
        BackColor = AppleTheme.CardBackground;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppleTheme.WindowBackground);
        RectangleF rect = new(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using GraphicsPath path = AppleTheme.CreateRoundedRect(rect, CornerRadius);
        using SolidBrush bg = new(AppleTheme.CardBackground);
        using Pen pen = new(AppleTheme.HairlineBorder, 1f);
        g.FillPath(bg, path);
        g.DrawPath(pen, path);
    }
}

public class AppleStatusBadge : Control
{
    public Color BadgeBackColor { get; set; } = AppleTheme.NeutralFill;
    public Color DotColor { get; set; } = AppleTheme.TextSecondary;
    public Color BadgeTextColor { get; set; } = AppleTheme.TextPrimary;

    public AppleStatusBadge()
    {
        Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        Size = new Size(250, 28);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? AppleTheme.WindowBackground);
        RectangleF rect = new(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using GraphicsPath path = AppleTheme.CreateRoundedRect(rect, Height / 2f);
        using SolidBrush bgBrush = new(BadgeBackColor);
        g.FillPath(bgBrush, path);
        using SolidBrush dotBrush = new(DotColor);
        g.FillEllipse(dotBrush, 11f, (Height - 8f) / 2f, 8f, 8f);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(25, 0, Math.Max(0, Width - 32), Height), BadgeTextColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
