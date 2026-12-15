using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class StatCard : Control
{
    private readonly Font iconFont = new("Segoe MDL2 Assets", 13f);
    private readonly Font captionFont = new("Segoe UI", 10f);
    private readonly Font subFont = new("Segoe UI", 9f);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Caption { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Value { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Sub { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Icon { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Accent { get; set; } = Theme.Primary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ValueColor { get; set; } = Theme.Text;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color SubColor { get; set; } = Theme.Muted;

    public StatCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(260, 116);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);
        float s = DeviceDpi / 96f;
        int P(int v) => (int)(v * s);

        using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), P(10)))
        using (var fill = new SolidBrush(Color.White))
        using (var pen = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        // İkon dairəsi (sağ yuxarıda)
        int d = P(36);
        var circle = new Rectangle(Width - P(20) - d, P(18), d, d);
        using (var brush = new SolidBrush(Color.FromArgb(35, Accent))) g.FillEllipse(brush, circle);
        TextRenderer.DrawText(g, Icon, iconFont, circle, Accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(g, Caption, captionFont, new Rectangle(P(20), P(18), circle.Left - P(28), P(22)), Theme.Muted, left);
        TextRenderer.DrawText(g, Value, Theme.Number, new Rectangle(P(18), P(44), Width - P(36), P(40)), ValueColor, left);
        TextRenderer.DrawText(g, Sub, subFont, new Rectangle(P(20), P(86), Width - P(40), P(20)), SubColor, left);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { iconFont.Dispose(); captionFont.Dispose(); subFont.Dispose(); }
        base.Dispose(disposing);
    }
}