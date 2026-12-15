using System.Drawing.Drawing2D;
using System.Globalization;
using SmartBudget.Models;

namespace SmartBudget.UI;

public class TransactionRow : Control
{
    public Transaction Item { get; }
    public LinkLabel EditLink { get; }
    public LinkLabel DeleteLink { get; }

    private readonly Category? category;
    private readonly Font nameFont = new("Segoe UI Semibold", 10.5f);
    private readonly Font smallFont = new("Segoe UI", 9f);
    private readonly Font amountFont = new("Segoe UI", 11.5f, FontStyle.Bold);
    private readonly Font letterFont = new("Segoe UI Semibold", 11f);
    private static readonly CultureInfo Az = new("az-Latn-AZ");

    private float S => DeviceDpi / 96f;
    private int CardHeight => Height - (int)(8 * S);   // sətirlər arası 8px boşluq

    public TransactionRow(Transaction item, Category? category)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Item = item;
        this.category = category;
        BackColor = Color.White;
        Height = (int)(66 * S);

        EditLink = MakeLink("Redaktə", Theme.Primary);
        DeleteLink = MakeLink("Sil", Theme.Expense);
    }

    private LinkLabel MakeLink(string text, Color color)
    {
        var l = new LinkLabel
        {
            Text = text,
            Font = new Font("Segoe UI Semibold", 9.5f),
            LinkColor = color,
            ActiveLinkColor = color,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            BackColor = Color.White
        };
        Controls.Add(l);
        return l;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (DeleteLink == null) return;
        int right = Width - (int)(20 * S);
        int y = (CardHeight - DeleteLink.Height) / 2;
        DeleteLink.Location = new Point(right - DeleteLink.Width, y);
        EditLink.Location = new Point(DeleteLink.Left - (int)(16 * S) - EditLink.Width, y);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);
        float s = S;
        int ch = CardHeight, W = Width;
        int P(int v) => (int)(v * s);

        // Kart
        using (var path = Theme.RoundedRect(new Rectangle(0, 0, W - 1, ch - 1), P(10)))
        using (var fill = new SolidBrush(Color.White))
        using (var pen = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        // Kateqoriyanın rəngli dairəsi və ilk hərfi
        Color catColor = category != null ? Theme.FromHex(category.ColorHex) : Theme.Muted;
        string catName = category?.Name ?? "Kateqoriyasız";
        int d = P(38);
        var circle = new Rectangle(P(14), (ch - d) / 2, d, d);
        using (var brush = new SolidBrush(Color.FromArgb(45, catColor))) g.FillEllipse(brush, circle);
        TextRenderer.DrawText(g, catName.Substring(0, 1).ToUpper(), letterFont, circle, catColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // Kateqoriya və qeyd
        int x = circle.Right + P(14);
        int dateX = (int)(W * 0.45);
        var left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(g, catName, nameFont, new Rectangle(x, P(11), dateX - x - P(16), P(22)), Theme.Text, left);
        string note = Item.Note == "" ? (Item.Type == TransactionType.Income ? "Gəlir" : "Xərc") : Item.Note;
        TextRenderer.DrawText(g, note, smallFont, new Rectangle(x, P(33), dateX - x - P(16), P(18)), Theme.Muted, left);

        // Tarix
        TextRenderer.DrawText(g, Item.Date.ToString("d MMMM yyyy", Az), smallFont,
            new Rectangle(dateX, 0, P(160), ch), Theme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        // Məbləğ: gəlir yaşıl "+", xərc qırmızı "−"
        bool income = Item.Type == TransactionType.Income;
        string amount = (income ? "+" : "−") + Theme.Money(Item.Amount);
        int amountRight = (EditLink?.Left ?? W) - P(28);
        TextRenderer.DrawText(g, amount, amountFont, new Rectangle(amountRight - P(180), 0, P(180), ch),
            income ? Theme.Income : Theme.Expense, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { nameFont.Dispose(); smallFont.Dispose(); amountFont.Dispose(); letterFont.Dispose(); }
        base.Dispose(disposing);
    }
}