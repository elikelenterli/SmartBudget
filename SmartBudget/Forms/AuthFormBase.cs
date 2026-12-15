using System.Drawing.Drawing2D;
using SmartBudget.UI;

namespace SmartBudget.Forms;

public class AuthFormBase : Form
{
    protected readonly Panel Body;   // sağ tərəf: forma burada qurulur
    private readonly Panel side;     // sol tərəf: tünd yaşıl panel
    private readonly string headline, subline;

    private readonly Font logoFont = new("Segoe UI", 17f, FontStyle.Bold);
    private readonly Font brandFont = new("Segoe UI Semibold", 17f);
    private readonly Font headFont = new("Segoe UI Semibold", 19f);
    private readonly Font subFont = new("Segoe UI", 10f);
    private readonly Font smallFont = new("Segoe UI", 8.5f);

    public AuthFormBase(string headline, string subline, int height)
    {
        this.headline = headline;
        this.subline = subline;

        SuspendLayout();   // ResumeLayout törəmə formanın sonunda çağırılır
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(880, height);
        BackColor = Color.White;
        Font = Theme.Body;
        Text = "Büdcəm";
        DoubleBuffered = true;

        // Sağ tərəf (Fill birinci əlavə olunur)
        Body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        Controls.Add(Body);

        // Sol tərəf
        side = new Panel { Dock = DockStyle.Left, Width = 360, BackColor = Theme.Sidebar };
        side.Paint += PaintSide;
        Controls.Add(side);

        // Bağla düyməsi
        var close = new Label
        {
            Text = "✕",
            Font = new Font("Segoe UI", 12f),
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(486, 14),
            Cursor = Cursors.Hand
        };
        close.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        close.MouseEnter += (_, _) => close.ForeColor = Theme.Text;
        close.MouseLeave += (_, _) => close.ForeColor = Theme.Muted;
        Body.Controls.Add(close);

        WindowHelper.MakeDraggable(this, side, Body);
        WindowHelper.RoundCorners(this);
    }

    // ===== Sol panel: loqo, şüar, dekorativ diaqram =====
    private void PaintSide(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = side.Width / 360f;
        int Y(int v) => (int)(v * s);

        // Loqo: yaşıl kvadratda ₼
        var logo = new Rectangle(Y(40), Y(40), Y(44), Y(44));
        using (var path = Theme.RoundedRect(logo, Y(12)))
        using (var brush = new SolidBrush(Theme.Accent))
            g.FillPath(brush, path);
        TextRenderer.DrawText(g, "₼", logoFont, logo, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Büdcəm", brandFont,
            new Rectangle(Y(96), Y(40), Y(220), Y(44)), Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        // Şüar
        TextRenderer.DrawText(g, headline, headFont, new Rectangle(Y(40), Y(130), Y(290), Y(110)),
            Color.White, TextFormatFlags.WordBreak);
        TextRenderer.DrawText(g, subline, subFont, new Rectangle(Y(40), Y(244), Y(290), Y(70)),
            Theme.SidebarText, TextFormatFlags.WordBreak);

        // Dekorativ sütun diaqramı (aşağıda)
        int[] heights = { 46, 70, 58, 92, 76, 118 };
        int baseY = side.Height - Y(64);
        for (int i = 0; i < heights.Length; i++)
        {
            var bar = new Rectangle(Y(40 + i * 46), baseY - Y(heights[i]), Y(28), Y(heights[i]));
            Color color = i == heights.Length - 1 ? Theme.Accent : Color.FromArgb(40, 255, 255, 255);
            using var path = Theme.RoundedRect(bar, Y(6));
            using var brush = new SolidBrush(color);
            g.FillPath(brush, path);
        }
        using (var pen = new Pen(Color.FromArgb(60, 255, 255, 255)))
            g.DrawLine(pen, Y(40), baseY, Y(316), baseY);
        TextRenderer.DrawText(g, "Son 6 ayın xərcləri", smallFont, new Point(Y(40), baseY + Y(12)), Theme.SidebarText);
    }

    // ===== Köməkçi metodlar =====
    protected InputField AddField(string caption, int x, int y, int width, bool password)
    {
        Body.Controls.Add(new Label
        {
            Text = caption,
            Font = Theme.Label,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(x, y)
        });
        var field = new InputField { Location = new Point(x, y + 24), Size = new Size(width, 42), Password = password };
        Body.Controls.Add(field);
        return field;
    }

    protected void AddLinkRow(int x, int y, string text, string linkText, Action onClick)
    {
        var row = new FlowLayoutPanel
        {
            Location = new Point(x, y),
            Size = new Size(408, 30),
            BackColor = Color.White,
            WrapContents = false
        };
        row.Controls.Add(new Label
        {
            Text = text,
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Margin = new Padding(0, 0, 2, 0)
        });
        var link = new LinkLabel
        {
            Text = linkText,
            Font = new Font("Segoe UI Semibold", 10f),
            LinkColor = Theme.Primary,
            ActiveLinkColor = Theme.PrimaryDark,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            Margin = new Padding(0)
        };
        link.Click += (_, _) => onClick();
        row.Controls.Add(link);
        Body.Controls.Add(row);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            logoFont.Dispose(); brandFont.Dispose(); headFont.Dispose(); subFont.Dispose(); smallFont.Dispose();
        }
        base.Dispose(disposing);
    }
}