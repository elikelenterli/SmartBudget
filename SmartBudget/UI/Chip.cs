using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class Chip : Control
{
    private bool hover, selected;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected { get => selected; set { selected = value; Invalidate(); } }

    // Seçiləndə hansı rəngdə olsun (standart: qəhvə)
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color SelectedColor { get; set; } = Theme.Primary;

    public Chip()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = new Font("Segoe UI Semibold", 9.5f);
        Cursor = Cursors.Hand;
        Size = new Size(90, 36);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);

        Color fill = selected ? SelectedColor : hover ? Theme.PrimarySoftHover : Theme.Soft;
        Color text = selected ? Color.White : Theme.Text;

        using var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), (Height - 1) / 2);
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}