using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class DonutChart : Control
{
    private readonly List<(string name, decimal amount, Color color)> data;
    private readonly Font titleFont = new("Segoe UI Semibold", 12f);
    private readonly Font smallFont = new("Segoe UI", 9f);
    private readonly Font totalFont = new("Segoe UI", 13f, FontStyle.Bold);
    private readonly Font legendBold = new("Segoe UI Semibold", 9f);

    public DonutChart(List<(string name, decimal amount, Color color)> source)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(420, 330);

        // Ən çox 5 kateqoriya göstərilir, qalanları "Digərləri" kimi birləşir
        data = source.Take(5).ToList();
        if (source.Count > 5)
            data.Add(("Digərləri", source.Skip(5).Sum(x => x.amount), Theme.Muted));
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
        TextRenderer.DrawText(g, "Bu ayın xərcləri", titleFont, new Point(P(20), P(16)), Theme.Text);

        decimal total = data.Sum(x => x.amount);
        if (total == 0)
        {
            TextRenderer.DrawText(g, "Bu ay hələ xərc yoxdur", Theme.Body,
                new Rectangle(0, P(50), Width, Height - P(50)), Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        // Donut
        int size = Math.Min(Height - P(84), (int)(Width * 0.46));
        var ring = new Rectangle(P(20), P(60) + (Height - P(84) - size) / 2, size, size);
        float start = -90;
        foreach (var (_, amount, color) in data)
        {
            float sweep = (float)(amount / total * 360);
            using var brush = new SolidBrush(color);
            g.FillPie(brush, ring, start, sweep);
            start += sweep;
        }
        // Ortadakı boşluq
        int hole = (int)(size * 0.62);
        var inner = new Rectangle(ring.X + (size - hole) / 2, ring.Y + (size - hole) / 2, hole, hole);
        using (var white = new SolidBrush(Color.White)) g.FillEllipse(white, inner);

        // Ortada ümumi məbləğ
        TextRenderer.DrawText(g, Theme.Money(total), totalFont,
            new Rectangle(inner.X, inner.Y + inner.Height / 2 - P(22), inner.Width, P(26)),
            Theme.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "cəmi xərc", smallFont,
            new Rectangle(inner.X, inner.Y + inner.Height / 2 + P(4), inner.Width, P(20)),
            Theme.Muted, TextFormatFlags.HorizontalCenter);

        // Legenda (sağda)
        int lx = ring.Right + P(24), lw = Width - lx - P(20);
        int rowH = P(30);
        int ly = ring.Y + (size - rowH * data.Count) / 2;
        foreach (var (name, amount, color) in data)
        {
            int dot = P(10);
            using (var brush = new SolidBrush(color)) g.FillEllipse(brush, lx, ly + (rowH - dot) / 2, dot, dot);

            int pct = (int)Math.Round(amount / total * 100);
            TextRenderer.DrawText(g, name, smallFont, new Rectangle(lx + P(18), ly, lw - P(18) - P(48), rowH),
                Theme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, $"{pct}%", legendBold, new Rectangle(lx + lw - P(48), ly, P(48), rowH),
                Theme.Text, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            ly += rowH;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { titleFont.Dispose(); smallFont.Dispose(); totalFont.Dispose(); legendBold.Dispose(); }
        base.Dispose(disposing);
    }
}