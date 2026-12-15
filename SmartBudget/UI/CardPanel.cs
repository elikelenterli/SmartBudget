using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class CardPanel : Panel
{
    public CardPanel()
    {
        BackColor = Color.White;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);

        float s = DeviceDpi / 96f;
        using var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), (int)(10 * s));
        using var fill = new SolidBrush(Color.White);
        using var pen = new Pen(Theme.Border);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
    }
}