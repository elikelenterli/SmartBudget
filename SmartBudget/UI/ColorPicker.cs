using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class ColorPicker : Control
{
    // Layihənin isti palitrasına uyğun rənglər
    public static readonly string[] Palette =
    {
        "#C08552", "#6F4E37", "#D9A441", "#D4836B", "#C0453A", "#8E5E8C",
        "#5B7A99", "#4F6D7A", "#5E8C4A", "#7FA36B", "#A3B86C", "#9C8B7A"
    };

    private string selected = Palette[0];
    private int hoverIndex = -1;
    private readonly Font checkFont = new("Segoe UI", 11f, FontStyle.Bold);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SelectedHex
    {
        get => selected;
        set { selected = value.ToUpper(); Invalidate(); }
    }

    public ColorPicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(364, 84);
        Cursor = Cursors.Hand;
    }

    // Hər rəngin dairəsi: 6 sütun, 2 sıra
    private Rectangle CellRect(int i)
    {
        int cols = 6;
        float cellW = Width / (float)cols, cellH = Height / 2f;
        int d = (int)Math.Min(cellW * 0.7f, cellH * 0.78f);
        int cx = (int)(cellW * (i % cols) + cellW / 2), cy = (int)(cellH * (i / cols) + cellH / 2);
        return new Rectangle(cx - d / 2, cy - d / 2, d, d);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int idx = Enumerable.Range(0, Palette.Length).FirstOrDefault(i => CellRect(i).Contains(e.Location), -1);
        if (idx != hoverIndex) { hoverIndex = idx; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hoverIndex = -1; Invalidate(); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        for (int i = 0; i < Palette.Length; i++)
            if (CellRect(i).Contains(e.Location)) { SelectedHex = Palette[i]; return; }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Color.White);

        for (int i = 0; i < Palette.Length; i++)
        {
            var r = CellRect(i);
            bool isSelected = Palette[i] == selected;

            // Seçilən və ya üzərinə gəlinən rəngin ətrafında halqa
            if (isSelected || i == hoverIndex)
            {
                var ring = Rectangle.Inflate(r, r.Width / 7, r.Height / 7);
                using var pen = new Pen(isSelected ? Theme.Text : Theme.Border, isSelected ? 2f : 1.5f);
                g.DrawEllipse(pen, ring);
            }

            using (var brush = new SolidBrush(Theme.FromHex(Palette[i]))) g.FillEllipse(brush, r);
            if (isSelected)
                TextRenderer.DrawText(g, "✓", checkFont, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) checkFont.Dispose();
        base.Dispose(disposing);
    }
}