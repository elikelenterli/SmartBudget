using System.Globalization;
using SmartBudget.Forms;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Views;

public class ReportView : UserControl
{
    private readonly MainForm main;
    private readonly Panel top;
    private readonly RoundedButton btnExport;
    private readonly List<Chip> chips = new();
    private readonly StatCard cIncome, cExpense, cBalance, cAvg;
    private readonly Label lblBiggest;
    private readonly CategoryTable tExpense, tIncome;
    private static readonly CultureInfo Az = new("az-Latn-AZ");

    private DateOnly from, to;

    public ReportView(MainForm main)
    {
        this.main = main;
        BackColor = Theme.Page;
        AutoScroll = true;
        float s = DeviceDpi / 96f;

        // ===== Dövr seçimi + ixrac düyməsi =====
        top = new Panel { BackColor = Theme.Page, Size = new Size(900, 48) };
        int x = 0;
        foreach (var (key, text) in new[] { ("month", "Bu ay"), ("lastMonth", "Keçən ay"), ("3months", "Son 3 ay"), ("year", "Bu il"), ("all", "Bütün dövr") })
        {
            var chip = new Chip { Text = text, Selected = key == "month", Location = new Point(x, 4) };
            chip.Width = (int)(TextRenderer.MeasureText(text, chip.Font).Width / s) + 34;
            chip.Click += (_, _) =>
            {
                foreach (var c in chips) c.Selected = c == chip;
                SetPeriod(key);
            };
            chips.Add(chip);
            top.Controls.Add(chip);
            x += chip.Width + 8;
        }
        btnExport = new RoundedButton { Text = "CSV-yə ixrac et", Size = new Size(170, 42), Location = new Point(700, 0) };
        btnExport.Click += (_, _) => Export();
        top.Controls.Add(btnExport);
        Controls.Add(top);

        // ===== Göstəricilər =====
        cIncome = new StatCard { Caption = "Gəlir", Icon = "\uE74A", Accent = Theme.Income, ValueColor = Theme.Income };
        cExpense = new StatCard { Caption = "Xərc", Icon = "\uE74B", Accent = Theme.Expense, ValueColor = Theme.Expense };
        cBalance = new StatCard { Caption = "Balans", Icon = "\uE825", Accent = Theme.Primary };
        cAvg = new StatCard { Caption = "Orta gündəlik xərc", Icon = "\uE787", Accent = Theme.Accent };
        Controls.AddRange(new Control[] { cIncome, cExpense, cBalance, cAvg });

        lblBiggest = new Label { Font = Theme.Body, ForeColor = Theme.Muted, AutoSize = true };
        Controls.Add(lblBiggest);

        // ===== Cədvəllər =====
        tExpense = new CategoryTable("Xərclər kateqoriyalar üzrə", Theme.Expense);
        tIncome = new CategoryTable("Gəlirlər kateqoriyalar üzrə", Theme.Income);
        Controls.Add(tExpense);
        Controls.Add(tIncome);

        SetPeriod("month");
    }

    private void SetPeriod(string key)
    {
        (from, to) = ReportService.Period(key);
        var data = ReportService.Build(from, to);
        string period = $"{from.ToString("d MMM yyyy", Az)} – {to.ToString("d MMM yyyy", Az)}";

        cIncome.Value = Theme.Money(data.Income);
        cIncome.Sub = period;
        cExpense.Value = Theme.Money(data.Expense);
        cExpense.Sub = $"{data.Count} əməliyyat";
        decimal balance = data.Income - data.Expense;
        cBalance.Value = Theme.Money(balance);
        cBalance.ValueColor = balance < 0 ? Theme.Expense : Theme.Text;
        cBalance.Sub = balance >= 0 ? "Qənaət" : "Xərc gəliri keçib";
        cAvg.Value = Theme.Money(data.AvgDailyExpense);
        cAvg.Sub = "Gündə orta hesabla";
        foreach (var c in new[] { cIncome, cExpense, cBalance, cAvg }) c.Invalidate();

        lblBiggest.Text = data.Biggest != null
            ? $"Ən böyük xərc:  {Theme.Money(data.Biggest.Amount)}, {data.BiggestCategory}, {data.Biggest.Date.ToString("d MMMM", Az)}" +
              (data.Biggest.Note != "" ? $" ({data.Biggest.Note})" : "")
            : "Bu dövrdə xərc yoxdur.";

        tExpense.SetData(data.ExpenseByCategory);
        tIncome.SetData(data.IncomeByCategory);
        LayoutAll();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LayoutAll();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutAll();
    }

    private void LayoutAll()
    {
        if (tIncome == null) return;
        float s = DeviceDpi / 96f;
        int gap = (int)(20 * s);
        int W = ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        if (W <= 0) return;
        int y = AutoScrollPosition.Y;

        // Yuxarı zolaq
        top.Bounds = new Rectangle(0, y, W, (int)(48 * s));
        btnExport.Left = top.Width - btnExport.Width;
        y += top.Height + (int)(12 * s);

        // 4 kart
        int cardW = (W - gap * 3) / 4, cardH = (int)(116 * s);
        var cards = new[] { cIncome, cExpense, cBalance, cAvg };
        for (int i = 0; i < 4; i++) cards[i].Bounds = new Rectangle(i * (cardW + gap), y, cardW, cardH);
        y += cardH + (int)(16 * s);

        // Ən böyük xərc
        lblBiggest.Location = new Point((int)(2 * s), y);
        y += lblBiggest.Height + (int)(16 * s);

        // İki cədvəl yan-yana
        int colW = (W - gap) / 2;
        tExpense.Bounds = new Rectangle(0, y, colW, (int)(tExpense.DesignHeight * s));
        tIncome.Bounds = new Rectangle(colW + gap, y, W - colW - gap, (int)(tIncome.DesignHeight * s));
    }

    private void Export()
    {
        using var dlg = new SaveFileDialog
        {
            Title = "Əməliyyatları ixrac et",
            Filter = "CSV faylı (Excel)|*.csv",
            FileName = $"emeliyyatlar_{from:yyyy-MM-dd}_{to:yyyy-MM-dd}.csv"
        };
        if (dlg.ShowDialog(main) != DialogResult.OK) return;

        try
        {
            int count = ReportService.ExportCsv(dlg.FileName, from, to);
            Dialog.Success(main, "Fayl hazırdır", $"{count} əməliyyat ixrac olundu. Faylı Excel ilə aça bilərsiniz.");
        }
        catch (IOException)
        {
            Dialog.Error(main, "Fayl yazılmadı", "Fayl başqa proqramda (məsələn, Excel-də) açıqdır. Onu bağlayıb yenidən cəhd edin.");
        }
    }
}