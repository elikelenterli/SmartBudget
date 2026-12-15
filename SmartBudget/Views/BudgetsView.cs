using System.Drawing.Drawing2D;
using System.Globalization;
using SmartBudget.Forms;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Views;

public class BudgetsView : UserControl
{
    private readonly MainForm main;
    private readonly Panel list;
    private readonly CardPanel summary;
    private readonly Label lblMonth, lblLimit, lblSpent, lblLeft;
    private static readonly CultureInfo Az = new("az-Latn-AZ");

    private DateOnly month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private double totalPct;

    public BudgetsView(MainForm main)
    {
        this.main = main;
        BackColor = Theme.Page;

        // ===== Siyahı =====
        list = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Page, Padding = new Padding(0, 18, 12, 0) };
        Controls.Add(list);

        // ===== Yuxarı =====
        var top = new Panel { Dock = DockStyle.Top, Height = 186, BackColor = Theme.Page };

        var btnPrev = new RoundedButton { Text = "‹", Variant = ButtonVariant.Outline, Font = new Font("Segoe UI", 14f), Location = new Point(0, 0), Size = new Size(40, 40) };
        btnPrev.Click += (_, _) => { month = month.AddMonths(-1); Reload(); };
        top.Controls.Add(btnPrev);

        lblMonth = new Label { Font = Theme.H2, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(46, 0), Size = new Size(160, 40) };
        top.Controls.Add(lblMonth);

        var btnNext = new RoundedButton { Text = "›", Variant = ButtonVariant.Outline, Font = new Font("Segoe UI", 14f), Location = new Point(212, 0), Size = new Size(40, 40) };
        btnNext.Click += (_, _) => { month = month.AddMonths(1); Reload(); };
        top.Controls.Add(btnNext);

        var btnCopy = new RoundedButton { Text = "Keçən aydan köçür", Variant = ButtonVariant.Soft, Location = new Point(276, 0), Size = new Size(190, 40) };
        btnCopy.Click += (_, _) => CopyPrevious();
        top.Controls.Add(btnCopy);

        // Xülasə kartı
        summary = new CardPanel { Dock = DockStyle.Bottom, Height = 116 };
        lblLimit = AddSummary("Ümumi limit", 24, Theme.Text);
        lblSpent = AddSummary("Xərclənib", 264, Theme.Expense);
        lblLeft = AddSummary("Qalıb", 504, Theme.Income);
        summary.Paint += DrawTotalBar;
        top.Controls.Add(summary);

        Controls.Add(top);
    }

    private Label AddSummary(string caption, int x, Color color)
    {
        summary.Controls.Add(new Label { Text = caption, Font = Theme.Body, ForeColor = Theme.Muted, AutoSize = true, Location = new Point(x, 16) });
        var value = new Label { Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = color, AutoSize = true, Location = new Point(x - 2, 38) };
        summary.Controls.Add(value);
        return value;
    }

    // Ümumi proqres zolağı (kartın altında)
    private void DrawTotalBar(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = DeviceDpi / 96f;
        var track = new Rectangle((int)(24 * s), summary.Height - (int)(26 * s), summary.Width - (int)(48 * s), (int)(8 * s));
        using (var path = Theme.RoundedRect(track, track.Height / 2))
        using (var brush = new SolidBrush(Theme.Soft))
            g.FillPath(brush, path);

        int w = (int)(track.Width * Math.Min(totalPct, 100) / 100);
        if (w <= 0) return;
        var bar = new Rectangle(track.X, track.Y, Math.Max(w, track.Height), track.Height);
        using var p2 = Theme.RoundedRect(bar, bar.Height / 2);
        using var b2 = new SolidBrush(BudgetRow.StateColor(totalPct));
        g.FillPath(b2, p2);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Reload();
    }

    private void Reload()
    {
        string m = month.ToString("MMMM yyyy", Az);
        lblMonth.Text = char.ToUpper(m[0]) + m[1..];

        var lines = BudgetService.GetMonth(month.Year, month.Month);

        // Xülasə: yalnız limiti olan kateqoriyalar üzrə
        var limited = lines.Where(l => l.Limit != null).ToList();
        decimal totalLimit = limited.Sum(l => l.Limit!.Value);
        decimal totalSpent = limited.Sum(l => l.Spent);
        totalPct = totalLimit > 0 ? (double)(totalSpent / totalLimit) * 100 : 0;

        lblLimit.Text = Theme.Money(totalLimit);
        lblSpent.Text = Theme.Money(totalSpent);
        lblLeft.Text = Theme.Money(totalLimit - totalSpent);
        lblLeft.ForeColor = totalLimit - totalSpent >= 0 ? Theme.Income : Theme.Expense;
        summary.Invalidate();

        // Sətirlər
        list.SuspendLayout();
        foreach (var c in list.Controls.Cast<Control>().ToList()) c.Dispose();
        for (int i = lines.Count - 1; i >= 0; i--)   // Dock = Top üçün tərsinə
        {
            var row = new BudgetRow(lines[i]) { Dock = DockStyle.Top };
            row.SetLink.Click += (_, _) => BeginInvoke(() => EditLimit(row.Line));
            list.Controls.Add(row);
        }
        list.ResumeLayout();
    }

    private void EditLimit(BudgetLine line)
    {
        using var form = new LimitForm(line.Category.Name, line.Limit);
        if (form.ShowDialog(main) != DialogResult.OK) return;

        if (form.Removed)
            BudgetService.RemoveLimit(line.Category.Id, month.Year, month.Month);
        else
        {
            var (ok, message) = BudgetService.SetLimit(line.Category.Id, month.Year, month.Month, form.Limit);
            if (!ok) Dialog.Error(main, "Limit saxlanmadı", message);
        }
        Reload();
    }

    private void CopyPrevious()
    {
        int count = BudgetService.CopyFromPreviousMonth(month.Year, month.Month);
        if (count == 0)
            Dialog.Error(main, "Köçürüləcək limit yoxdur", "Keçən ay üçün limit təyin edilməyib və ya bütün limitlər artıq bu ayda var.");
        else
            Dialog.Success(main, "Limitlər köçürüldü", $"{count} kateqoriyanın limiti keçən aydan bu aya köçürüldü.");
        Reload();
    }
}