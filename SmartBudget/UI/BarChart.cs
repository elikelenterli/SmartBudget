using System.Drawing.Drawing2D;
using System.Globalization;

namespace SmartBudget.UI;

public class BarChart : Control
{
    private readonly List<(string label, decimal income, decimal expense)> data;
    private readonly Font titleFont = new("Segoe UI Semibold", 12f);
    private readonly Font smallFont = new("Segoe UI", 8.5f);

    public BarChart(List<(string label, decimal income, decimal expense)> data)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        this.data = data;
        Size = new Size(600, 330);
    }

    // Oxunaqlı maksimum: 1, 2, 5 × 10ⁿ (məsələn 1340 → 2000)
    private static decimal NiceMax(decimal value)
    {
        if (value <= 0) return 100;
        double exp = Math.Pow(10, Math.Floor(Math.Log10((double)value)));
        foreach (var f in new[] { 1, 2, 5, 10 })
            if ((double)value <= f * exp) return (decimal)(f * exp);
        return value;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);
        float s = DeviceDpi / 96f;
        int P(int v) => (int)(v * s);

        // Kart və başlıq
        using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), P(10)))
        using (var fill = new SolidBrush(Color.White))
        using (var pen = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
        TextRenderer.DrawText(g, "Son 6 ay: gəlir və xərc", titleFont, new Point(P(20), P(16)), Theme.Text);

        // Legenda (sağ yuxarıda)
        int lx = Width - P(150);
        DrawLegend(g, lx, P(22), Theme.Income, "Gəlir", s);
        DrawLegend(g, lx + P(70), P(22), Theme.Expense, "Xərc", s);

        // Diaqram sahəsi
        var plot = Rectangle.FromLTRB(P(64), P(64), Width - P(20), Height - P(40));
        decimal max = NiceMax(data.Count == 0 ? 0 : data.Max(d => Math.Max(d.income, d.expense)));

        // Üfüqi xətlər və dəyərlər
        using var gridPen = new Pen(Theme.Border) { DashStyle = DashStyle.Dash };
        for (int i = 0; i <= 4; i++)
        {
            int y = plot.Bottom - (int)(plot.Height * i / 4.0);
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            string label = (max * i / 4).ToString("#,0", CultureInfo.InvariantCulture);
            TextRenderer.DrawText(g, label, smallFont, new Rectangle(0, y - P(10), plot.Left - P(8), P(20)),
                Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        if (data.All(d => d.income == 0 && d.expense == 0))
        {
            TextRenderer.DrawText(g, "Hələ məlumat yoxdur", Theme.Body, plot, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        // Sütunlar
        float group = plot.Width / (float)data.Count;
        int barW = (int)Math.Min(group * 0.28f, P(28));
        for (int i = 0; i < data.Count; i++)
        {
            int center = plot.Left + (int)(group * i + group / 2);
            DrawBar(g, center - barW - P(2), barW, data[i].income, max, plot, Theme.Income, s);
            DrawBar(g, center + P(2), barW, data[i].expense, max, plot, Theme.Expense, s);
            TextRenderer.DrawText(g, data[i].label, smallFont, new Rectangle(center - P(30), plot.Bottom + P(8), P(60), P(20)),
                Theme.Muted, TextFormatFlags.HorizontalCenter);
        }
    }

    private static void DrawBar(Graphics g, int x, int w, decimal value, decimal max, Rectangle plot, Color color, float s)
    {
        if (value <= 0) return;
        int h = Math.Max((int)(plot.Height * (double)(value / max)), (int)(3 * s));
        var rect = new Rectangle(x, plot.Bottom - h, w, h);
        using var path = Theme.RoundedRect(rect, (int)(4 * s));
        using var brush = new SolidBrush(color);
        g.FillPath(brush, path);
    }

    private void DrawLegend(Graphics g, int x, int y, Color color, string text, float s)
    {
        int d = (int)(10 * s);
        using (var brush = new SolidBrush(color)) g.FillEllipse(brush, x, y + (int)(3 * s), d, d);
        TextRenderer.DrawText(g, text, smallFont, new Point(x + d + (int)(6 * s), y), Theme.Muted);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { titleFont.Dispose(); smallFont.Dispose(); }
        base.Dispose(disposing);
    }
}