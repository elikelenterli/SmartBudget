using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public enum ButtonVariant
{
    Primary,   // yaşıl fon, ağ yazı
    Soft,      // açıq yaşıl fon, yaşıl yazı
    Danger,    // qırmızı fon, ağ yazı
    Outline    // ağ fon, haşiyə
}

public class RoundedButton : Button
{
    private bool hover;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = Theme.Radius;

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = new Font("Segoe UI Semibold", 10f);
        Cursor = Cursors.Hand;
        Size = new Size(150, 42);
    }

    protected override bool ShowFocusCues => false;

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);

        Color fill, text, border = Color.Empty;
        if (!Enabled)
        {
            fill = Theme.Soft; text = Theme.Muted;
        }
        else switch (Variant)
            {
                case ButtonVariant.Soft:
                    fill = hover ? Theme.PrimarySoftHover : Theme.PrimarySoft; text = Theme.PrimaryDark; break;
                case ButtonVariant.Danger:
                    fill = hover ? Theme.ExpenseDark : Theme.Expense; text = Color.White; break;
                case ButtonVariant.Outline:
                    fill = hover ? Theme.Soft : Color.White; text = Theme.Text; border = Theme.Border; break;
                default:
                    fill = hover ? Theme.PrimaryDark : Theme.Primary; text = Color.White; break;
            }

        using var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
        if (border != Color.Empty)
        {
            using var pen = new Pen(border);
            g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}