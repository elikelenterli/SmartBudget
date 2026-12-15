using System.Drawing.Drawing2D;
using SmartBudget.Services;

namespace SmartBudget.UI;

public class CategoryTable : Control
{
    private readonly string title;
    private readonly Color totalColor;
    private List<CategoryStat> rows = new();

    private readonly Font titleFont = new("Segoe UI Semibold", 12f);
    private readonly Font nameFont = new("Segoe UI Semibold", 10f);
    private readonly Font smallFont = new("Segoe UI", 9f);
    private readonly Font amountFont = new("Segoe UI", 10f, FontStyle.Bold);

    public int DesignHeight => 64 + Math.Max(1, rows.Count) * 46 + 14;

    public CategoryTable(string title, Color totalColor)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        this.title = title;
        this.totalColor = totalColor;
        Size = new Size(500, 300);
    }

    public void SetData(List<CategoryStat> data)
    {
        rows = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);
        float s = DeviceDpi / 96f;
        int P(int v) => (int)(v * s);
        int W = Width;

        using (var path = Theme.RoundedRect(new Rectangle(0, 0, W - 1, Height - 1), P(10)))
        using (var fill = new SolidBrush(Color.White))
        using (var pen = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
        TextRenderer.DrawText(g, title, titleFont, new Point(P(20), P(16)), Theme.Text);

        if (rows.Count == 0)
        {
            TextRenderer.DrawText(g, "Bu dövrdə məlumat yoxdur.", Theme.Body, new Point(P(20), P(70)), Theme.Muted);
            return;
        }

        // Sütunların yeri (enə nisbətən)
        int countX = (int)(W * 0.42), barX = (int)(W * 0.58), barW = (int)(W * 0.16);
        int amountRight = W - P(20);

        using var line = new Pen(Theme.Border);
        int y = P(58);
        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            if (i > 0) g.DrawLine(line, P(20), y, W - P(20), y);
            int rowH = P(46);

            // Rəngli nöqtə və ad
            int dot = P(10);
            using (var brush = new SolidBrush(r.Color)) g.FillEllipse(brush, P(20), y + (rowH - dot) / 2, dot, dot);
            TextRenderer.DrawText(g, r.Name, nameFont, new Rectangle(P(40), y, countX - P(48), rowH), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // Əməliyyat sayı
            TextRenderer.DrawText(g, $"{r.Count} əməliyyat", smallFont, new Rectangle(countX, y, barX - countX - P(8), rowH),
                Theme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // Faiz zolağı və faiz
            var track = new Rectangle(barX, y + rowH / 2 - P(3), barW, P(6));
            using (var path = Theme.RoundedRect(track, track.Height / 2))
            using (var brush = new SolidBrush(Theme.Soft))
                g.FillPath(brush, path);
            int fw = (int)(barW * Math.Min(r.Percent, 100) / 100);
            if (fw > 0)
            {
                using var path = Theme.RoundedRect(new Rectangle(track.X, track.Y, Math.Max(fw, track.Height), track.Height), track.Height / 2);
                using var brush = new SolidBrush(r.Color);
                g.FillPath(brush, path);
            }
            TextRenderer.DrawText(g, $"{Math.Round(r.Percent)}%", smallFont, new Rectangle(track.Right + P(8), y, P(44), rowH),
                Theme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            // Məbləğ
            TextRenderer.DrawText(g, Theme.Money(r.Amount), amountFont, new Rectangle(amountRight - P(140), y, P(140), rowH),
                totalColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            y += rowH;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { titleFont.Dispose(); nameFont.Dispose(); smallFont.Dispose(); amountFont.Dispose(); }
        base.Dispose(disposing);
    }
}