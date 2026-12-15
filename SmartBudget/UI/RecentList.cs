using System.Drawing.Drawing2D;
using System.Globalization;
using SmartBudget.Models;

namespace SmartBudget.UI;

public class RecentList : Control
{
    private readonly List<(Transaction t, Category? c)> rows;
    public LinkLabel ShowAllLink { get; }

    private readonly Font titleFont = new("Segoe UI Semibold", 12f);
    private readonly Font nameFont = new("Segoe UI Semibold", 10f);
    private readonly Font smallFont = new("Segoe UI", 9f);
    private readonly Font amountFont = new("Segoe UI", 10.5f, FontStyle.Bold);
    private readonly Font letterFont = new("Segoe UI Semibold", 10f);
    private static readonly CultureInfo Az = new("az-Latn-AZ");

    // Dizayn hündürlüyü (96 DPI üçün)
    public int DesignHeight => 64 + Math.Max(1, rows.Count) * 52 + 12;

    public RecentList(List<(Transaction t, Category? c)> rows)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        this.rows = rows;
        BackColor = Color.White;

        ShowAllLink = new LinkLabel
        {
            Text = "Hamısına bax",
            Font = new Font("Segoe UI Semibold", 9.5f),
            LinkColor = Theme.Primary,
            ActiveLinkColor = Theme.PrimaryDark,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            BackColor = Color.White
        };
        Controls.Add(ShowAllLink);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (ShowAllLink == null) return;
        float s = DeviceDpi / 96f;
        ShowAllLink.Location = new Point(Width - (int)(20 * s) - ShowAllLink.Width, (int)(20 * s));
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
        TextRenderer.DrawText(g, "Son əməliyyatlar", titleFont, new Point(P(20), P(16)), Theme.Text);

        if (rows.Count == 0)
        {
            TextRenderer.DrawText(g, "Hələ əməliyyat yoxdur. Yuxarıdakı \"+ Yeni əməliyyat\" düyməsi ilə başlayın.",
                Theme.Body, new Point(P(20), P(70)), Theme.Muted);
            return;
        }

        using var line = new Pen(Theme.Border);
        int y = P(56);
        for (int i = 0; i < rows.Count; i++)
        {
            var (t, c) = rows[i];
            if (i > 0) g.DrawLine(line, P(20), y, Width - P(20), y);

            Color color = c != null ? Theme.FromHex(c.ColorHex) : Theme.Muted;
            string name = c?.Name ?? "Kateqoriyasız";

            int d = P(34);
            var circle = new Rectangle(P(20), y + P(9), d, d);
            using (var brush = new SolidBrush(Color.FromArgb(45, color))) g.FillEllipse(brush, circle);
            TextRenderer.DrawText(g, name.Substring(0, 1).ToUpper(), letterFont, circle, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int x = circle.Right + P(12);
            int dateX = (int)(Width * 0.5);
            var left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, name, nameFont, new Rectangle(x, y + P(8), dateX - x - P(12), P(20)), Theme.Text, left);
            TextRenderer.DrawText(g, t.Note == "" ? "Qeyd yoxdur" : t.Note, smallFont,
                new Rectangle(x, y + P(28), dateX - x - P(12), P(18)), Theme.Muted, left);

            TextRenderer.DrawText(g, t.Date.ToString("d MMMM", Az), smallFont,
                new Rectangle(dateX, y, P(140), P(52)), Theme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            bool income = t.Type == TransactionType.Income;
            TextRenderer.DrawText(g, (income ? "+" : "−") + Theme.Money(t.Amount), amountFont,
                new Rectangle(Width - P(220), y, P(200), P(52)), income ? Theme.Income : Theme.Expense,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            y += P(52);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            titleFont.Dispose(); nameFont.Dispose(); smallFont.Dispose(); amountFont.Dispose(); letterFont.Dispose();
        }
        base.Dispose(disposing);
    }
}