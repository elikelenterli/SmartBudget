using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public enum DialogKind { Success, Error, Question }

public class Dialog : Form
{
    private readonly DialogKind kind;
    private readonly Font iconFont = new("Segoe UI", 15f, FontStyle.Bold);

    private Dialog(DialogKind kind, string title, string message, string okText, string? cancelText, bool danger)
    {
        this.kind = kind;
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        BackColor = Color.White;
        DoubleBuffered = true;

        const int width = 440, textX = 88, textW = width - textX - 28;

        Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI Semibold", 13f),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(textX - 2, 28)
        });

        // Mesajın hündürlüyünü ölçürük ki, uzun mətn sığsın
        var msgFont = new Font("Segoe UI", 10f);
        float scale = DeviceDpi / 96f;
        var size = TextRenderer.MeasureText(message, msgFont,
            new Size((int)(textW * scale), 0), TextFormatFlags.WordBreak);
        int msgHeight = (int)Math.Ceiling(size.Height / scale);

        Controls.Add(new Label
        {
            Text = message,
            Font = msgFont,
            ForeColor = Theme.Muted,
            Location = new Point(textX, 60),
            Size = new Size(textW, msgHeight + 4)
        });

        int y = Math.Max(60 + msgHeight + 24, 100);
        var ok = new RoundedButton
        {
            Text = okText,
            Variant = danger ? ButtonVariant.Danger : ButtonVariant.Primary,
            Size = new Size(120, 40),
            Location = new Point(width - 28 - 120, y),
            DialogResult = DialogResult.OK
        };
        Controls.Add(ok);
        AcceptButton = ok;

        if (cancelText != null)
        {
            var cancel = new RoundedButton
            {
                Text = cancelText,
                Variant = ButtonVariant.Outline,
                Size = new Size(110, 40),
                Location = new Point(width - 28 - 120 - 10 - 110, y),
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(cancel);
            CancelButton = cancel;
        }
        else CancelButton = ok;

        ClientSize = new Size(width, y + 40 + 24);
        WindowHelper.MakeDraggable(this);
        WindowHelper.RoundCorners(this);
        ResumeLayout(false);
    }

    // Solda dairəvi ikon: ✓ / ! / ?
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = DeviceDpi / 96f;

        var (back, fore, glyph) = kind switch
        {
            DialogKind.Success => (Theme.PrimarySoft, Theme.Primary, "✓"),
            DialogKind.Error => (Theme.ExpenseSoft, Theme.Expense, "!"),
            _ => (Theme.PrimarySoft, Theme.PrimaryDark, "?")
        };

        var circle = new Rectangle((int)(28 * s), (int)(26 * s), (int)(44 * s), (int)(44 * s));
        using (var brush = new SolidBrush(back)) g.FillEllipse(brush, circle);
        TextRenderer.DrawText(g, glyph, iconFont, circle, fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        using var pen = new Pen(Theme.Border);
        g.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }

    private static DialogResult Show(IWin32Window? owner, Dialog d)
    {
        d.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
        return d.ShowDialog(owner);
    }

    public static bool Confirm(IWin32Window? owner, string title, string message,
                               string okText = "Bəli", string cancelText = "İmtina", bool danger = false)
    {
        using var d = new Dialog(DialogKind.Question, title, message, okText, cancelText, danger);
        return Show(owner, d) == DialogResult.OK;
    }

    public static void Success(IWin32Window? owner, string title, string message)
    {
        using var d = new Dialog(DialogKind.Success, title, message, "Oldu", null, false);
        Show(owner, d);
    }

    public static void Error(IWin32Window? owner, string title, string message)
    {
        using var d = new Dialog(DialogKind.Error, title, message, "Bağla", null, true);
        Show(owner, d);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) iconFont.Dispose();
        base.Dispose(disposing);
    }
}