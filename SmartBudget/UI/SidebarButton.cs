using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class SidebarButton : Control
{
    private bool hover, active;
    private readonly Font iconFont = new("Segoe MDL2 Assets", 12f);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active { get => active; set { active = value; Invalidate(); } }

    // Windows-un daxili ikon şriftindən simvol (məs. "\uE80F" = ev)
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Icon { get; set; } = "";

    public SidebarButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = new Font("Segoe UI Semibold", 10f);
        BackColor = Theme.Sidebar;
        Cursor = Cursors.Hand;
        Size = new Size(208, 44);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Sidebar);
        int h = Height;

        // Fon: aktiv və ya üzərinə gələndə
        if (active || hover)
        {
            using var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, h - 1), h / 5);
            using var brush = new SolidBrush(Theme.SidebarHover);
            g.FillPath(brush, path);
        }

        // Aktiv bölmədə solda karamel zolaq
        if (active)
        {
            var bar = new Rectangle(0, h / 4, Math.Max(3, h / 14), h / 2);
            using var path = Theme.RoundedRect(bar, bar.Width / 2);
            using var brush = new SolidBrush(Theme.Accent);
            g.FillPath(brush, path);
        }

        Color textColor = active || hover ? Color.White : Theme.SidebarText;

        var iconRect = new Rectangle(h * 2 / 5, 0, h * 3 / 5, h);
        TextRenderer.DrawText(g, Icon, iconFont, iconRect, active ? Theme.Accent : textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var textRect = new Rectangle(iconRect.Right + h / 4, 0, Width - iconRect.Right, h);
        TextRenderer.DrawText(g, Text, Font, textRect, textColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) iconFont.Dispose();
        base.Dispose(disposing);
    }
}