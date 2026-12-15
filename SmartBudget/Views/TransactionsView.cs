using System.Globalization;
using SmartBudget.Forms;
using SmartBudget.Models;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Views;

public class TransactionsView : UserControl
{
    private readonly MainForm main;
    private readonly Panel list;
    private readonly Label lblMonth, lblIncome, lblExpense, lblBalance;
    private readonly InputField txtSearch;
    private readonly List<Chip> typeChips = new();
    private static readonly CultureInfo Az = new("az-Latn-AZ");

    private DateOnly month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private TransactionType? typeFilter;   // null = hamısı

    public TransactionsView(MainForm main)
    {
        this.main = main;
        BackColor = Theme.Page;
        float s = DeviceDpi / 96f;

        // ===== Siyahı (Fill birinci) =====
        list = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Page, Padding = new Padding(0, 0, 12, 0) };
        Controls.Add(list);

        // ===== Yuxarı: ay, filtr, axtarış, cəmlər =====
        var top = new Panel { Dock = DockStyle.Top, Height = 116, BackColor = Theme.Page };

        var btnPrev = new RoundedButton { Text = "‹", Variant = ButtonVariant.Outline, Font = new Font("Segoe UI", 14f), Location = new Point(0, 0), Size = new Size(40, 40) };
        btnPrev.Click += (_, _) => { month = month.AddMonths(-1); Reload(); };
        top.Controls.Add(btnPrev);

        lblMonth = new Label { Font = Theme.H2, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(46, 0), Size = new Size(160, 40) };
        top.Controls.Add(lblMonth);

        var btnNext = new RoundedButton { Text = "›", Variant = ButtonVariant.Outline, Font = new Font("Segoe UI", 14f), Location = new Point(212, 0), Size = new Size(40, 40) };
        btnNext.Click += (_, _) => { month = month.AddMonths(1); Reload(); };
        top.Controls.Add(btnNext);

        int x = 280;
        foreach (var (text, value) in new (string, TransactionType?)[] { ("Hamısı", null), ("Gəlir", TransactionType.Income), ("Xərc", TransactionType.Expense) })
        {
            var chip = new Chip { Text = text, Selected = value == null, Location = new Point(x, 2) };
            chip.Width = (int)(TextRenderer.MeasureText(text, chip.Font).Width / s) + 34;
            chip.Click += (_, _) =>
            {
                typeFilter = value;
                foreach (var c in typeChips) c.Selected = c == chip;
                Reload();
            };
            typeChips.Add(chip);
            top.Controls.Add(chip);
            x += chip.Width + 8;
        }

        txtSearch = new InputField { Location = new Point(x + 16, 0), Size = new Size(260, 40), Placeholder = "Qeyd və ya kateqoriya üzrə axtar..." };
        txtSearch.Inner.TextChanged += (_, _) => Reload();
        top.Controls.Add(txtSearch);

        // Cəmlər
        lblIncome = SummaryLabel(0, Theme.Income);
        lblExpense = SummaryLabel(220, Theme.Expense);
        lblBalance = SummaryLabel(440, Theme.Text);
        top.Controls.Add(lblIncome);
        top.Controls.Add(lblExpense);
        top.Controls.Add(lblBalance);

        Controls.Add(top);
    }

    private static Label SummaryLabel(int x, Color color) => new()
    {
        Font = new Font("Segoe UI Semibold", 11f),
        ForeColor = color,
        AutoSize = true,
        Location = new Point(x, 64)
    };

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Reload();
    }

    public void Reload()
    {
        string m = month.ToString("MMMM yyyy", Az);
        lblMonth.Text = char.ToUpper(m[0]) + m[1..];

        var from = month;
        var to = month.AddMonths(1).AddDays(-1);
        var items = TransactionService.Query(from, to, typeFilter, txtSearch.Value);
        var categories = TransactionService.GetCategories().ToDictionary(c => c.Id);

        decimal income = items.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        decimal expense = items.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        lblIncome.Text = $"Gəlir:  +{Theme.Money(income)}";
        lblExpense.Text = $"Xərc:  −{Theme.Money(expense)}";
        lblBalance.Text = $"Balans:  {Theme.Money(income - expense)}";

        // Sətirlər (view böyüdüldükdən sonra qurulur, ona görə ölçülər real pikseldir)
        float s = DeviceDpi / 96f;
        list.SuspendLayout();
        foreach (var c in list.Controls.Cast<Control>().ToList()) c.Dispose();

        if (items.Count == 0)
        {
            list.Controls.Add(new Label
            {
                Text = "Bu ay üçün əməliyyat yoxdur.",
                Font = Theme.Body,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point((int)(2 * s), (int)(6 * s))
            });
            var btn = new RoundedButton
            {
                Text = "+  Əməliyyat əlavə et",
                Location = new Point(0, (int)(40 * s)),
                Size = new Size((int)(200 * s), (int)(42 * s))
            };
            btn.Click += (_, _) => main.OpenAddTransaction();
            list.Controls.Add(btn);
        }

        // Dock = Top ilə sonuncu əlavə olunan yuxarıda durur, ona görə tərsinə əlavə edirik
        for (int i = items.Count - 1; i >= 0; i--)
        {
            categories.TryGetValue(items[i].CategoryId, out var cat);
            var row = new TransactionRow(items[i], cat) { Dock = DockStyle.Top };
            row.EditLink.Click += (_, _) => BeginInvoke(() => Edit(row.Item.Id));
            row.DeleteLink.Click += (_, _) => BeginInvoke(() => Delete(row.Item));
            list.Controls.Add(row);
        }
        list.ResumeLayout();
    }

    private void Edit(int id)
    {
        using var form = new TransactionEditForm(id);
        if (form.ShowDialog(main) == DialogResult.OK) Reload();
    }

    private void Delete(Transaction t)
    {
        if (!Dialog.Confirm(main, "Əməliyyatı sil", $"{Theme.Money(t.Amount)} məbləğli əməliyyat silinsin?", "Sil", "İmtina", danger: true))
            return;
        TransactionService.Delete(t.Id);
        Reload();
    }
}