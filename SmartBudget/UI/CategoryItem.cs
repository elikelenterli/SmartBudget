using System.Drawing.Drawing2D;
using SmartBudget.Models;

namespace SmartBudget.UI;

public class CategoryItem : Control
{
    public Category Category { get; }
    public LinkLabel EditLink { get; }
    public LinkLabel DeleteLink { get; }

    private readonly int usage;
    private readonly Font nameFont = new("Segoe UI Semibold", 10.5f);
    private readonly Font smallFont = new("Segoe UI", 9f);
    private readonly Font letterFont = new("Segoe UI Semibold", 10.5f);

    private float S => DeviceDpi / 96f;

    public CategoryItem(Category category, int usage)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Category = category;
        this.usage = usage;
        BackColor = Color.White;
        Height = (int)(58 * S);

        EditLink = MakeLink("Dəyiş", Theme.Primary);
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
            BackColor = Color.White,
            TabStop = false
        };
        Controls.Add(l);
        return l;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (DeleteLink == null) return;
        int y = (Height - DeleteLink.Height) / 2;
        DeleteLink.Location = new Point(Width - (int)(4 * S) - DeleteLink.Width, y);
        EditLink.Location = new Point(DeleteLink.Left - (int)(16 * S) - EditLink.Width, y);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        float s = S;
        int P(int v) => (int)(v * s);
        Color color = Theme.FromHex(Category.ColorHex);

        // Rəngli dairə
        int d = P(34);
        var circle = new Rectangle(P(2), (Height - d) / 2, d, d);
        using (var brush = new SolidBrush(color)) g.FillEllipse(brush, circle);
        TextRenderer.DrawText(g, Category.Name.Substring(0, 1).ToUpper(), letterFont, circle, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        int x = circle.Right + P(14);
        int textW = (EditLink?.Left ?? Width) - x - P(12);
        var left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(g, Category.Name, nameFont, new Rectangle(x, P(9), textW, P(22)), Theme.Text, left);
        TextRenderer.DrawText(g, usage == 0 ? "Hələ istifadə olunmayıb" : $"{usage} əməliyyat", smallFont,
            new Rectangle(x, P(31), textW, P(18)), Theme.Muted, left);

        // Alt xətt
        using var pen = new Pen(Theme.Border);
        g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { nameFont.Dispose(); smallFont.Dispose(); letterFont.Dispose(); }
        base.Dispose(disposing);
    }
}