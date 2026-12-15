using System.Drawing.Drawing2D;
using SmartBudget.Services;

namespace SmartBudget.UI;

public class BudgetRow : Control
{
    public BudgetLine Line { get; }
    public LinkLabel SetLink { get; }

    private readonly Font nameFont = new("Segoe UI Semibold", 10.5f);
    private readonly Font smallFont = new("Segoe UI", 9f);
    private readonly Font pctFont = new("Segoe UI", 12f, FontStyle.Bold);
    private readonly Font letterFont = new("Segoe UI Semibold", 11f);

    private float S => DeviceDpi / 96f;
    private int CardHeight => Height - (int)(10 * S);

    // Faizə görə rəng: yaşıl → narıncı → qırmızı
    public static Color StateColor(double pct) =>
        pct > 100 ? Theme.Expense : pct >= 80 ? Theme.Warning : Theme.Income;

    public BudgetRow(BudgetLine line)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Line = line;
        BackColor = Color.White;
        Height = (int)(86 * S);

        SetLink = new LinkLabel
        {
            Text = line.Limit == null ? "Limit təyin et" : "Dəyiş",
            Font = new Font("Segoe UI Semibold", 9.5f),
            LinkColor = Theme.Primary,
            ActiveLinkColor = Theme.PrimaryDark,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            BackColor = Color.White
        };
        Controls.Add(SetLink);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (SetLink == null) return;
        SetLink.Location = new Point(Width - (int)(20 * S) - SetLink.Width, (CardHeight - SetLink.Height) / 2);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);
        float s = S;
        int P(int v) => (int)(v * s);
        int ch = CardHeight, W = Width;
        var c = Line.Category;
        Color catColor = Theme.FromHex(c.ColorHex);

        using (var path = Theme.RoundedRect(new Rectangle(0, 0, W - 1, ch - 1), P(10)))
        using (var fill = new SolidBrush(Color.White))
        using (var pen = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        // Kateqoriya dairəsi
        int d = P(38);
        var circle = new Rectangle(P(16), (ch - d) / 2, d, d);
        using (var brush = new SolidBrush(Color.FromArgb(45, catColor))) g.FillEllipse(brush, circle);
        TextRenderer.DrawText(g, c.Name.Substring(0, 1).ToUpper(), letterFont, circle, catColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // Sağ sütun: faiz və vəziyyət
        int rightEnd = (SetLink?.Left ?? W) - P(28);
        int rightW = P(170);
        int barEnd = rightEnd - rightW - P(24);

        int x = circle.Right + P(16);
        var left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(g, c.Name, nameFont, new Rectangle(x, P(12), barEnd - x, P(22)), Theme.Text, left);

        if (Line.Limit is decimal limit)
        {
            double pct = Line.Percent;
            Color state = StateColor(pct);

            TextRenderer.DrawText(g, $"{Theme.Money(Line.Spent)} / {Theme.Money(limit)}", smallFont,
                new Rectangle(x, P(34), barEnd - x, P(18)), Theme.Muted, left);

            // Proqres zolağı
            var track = new Rectangle(x, P(58), barEnd - x, P(8));
            using (var path = Theme.RoundedRect(track, track.Height / 2))
            using (var brush = new SolidBrush(Theme.Soft))
                g.FillPath(brush, path);
            int fillW = (int)(track.Width * Math.Min(pct, 100) / 100);
            if (fillW > 0)
            {
                var bar = new Rectangle(track.X, track.Y, Math.Max(fillW, track.Height), track.Height);
                using var path = Theme.RoundedRect(bar, bar.Height / 2);
                using var brush = new SolidBrush(state);
                g.FillPath(brush, path);
            }

            // Faiz və qalan / keçilən məbləğ
            TextRenderer.DrawText(g, $"{Math.Round(pct)}%", pctFont,
                new Rectangle(rightEnd - rightW, P(12), rightW, P(26)), state, TextFormatFlags.Right);
            decimal left2 = limit - Line.Spent;
            string status = left2 >= 0 ? $"Qalıb: {Theme.Money(left2)}" : $"Keçilib: {Theme.Money(-left2)}";
            TextRenderer.DrawText(g, status, smallFont,
                new Rectangle(rightEnd - rightW, P(42), rightW, P(18)), left2 >= 0 ? Theme.Muted : Theme.Expense, TextFormatFlags.Right);
        }
        else
        {
            TextRenderer.DrawText(g, $"Bu ay xərclənib: {Theme.Money(Line.Spent)}   |   Limit təyin edilməyib", smallFont,
                new Rectangle(x, P(36), barEnd - x + rightW, P(18)), Theme.Muted, left);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { nameFont.Dispose(); smallFont.Dispose(); pctFont.Dispose(); letterFont.Dispose(); }
        base.Dispose(disposing);
    }
}