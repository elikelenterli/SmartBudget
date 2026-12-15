using SmartBudget.Forms;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Views;

public class DashboardView : UserControl
{
    private readonly StatCard[] cards;
    private readonly BarChart bars;
    private readonly DonutChart donut;
    private readonly RecentList recent;

    public DashboardView(MainForm main)
    {
        BackColor = Theme.Page;
        AutoScroll = true;

        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = StatsService.MonthStart(today);
        var prevStart = monthStart.AddMonths(-1);

        var (income, expense) = StatsService.Totals(monthStart, StatsService.MonthEnd(today));
        var (prevIncome, prevExpense) = StatsService.Totals(prevStart, StatsService.MonthEnd(prevStart));
        decimal balance = StatsService.Balance();

        // ===== 4 göstərici =====
        var savingRate = income > 0 ? (int)Math.Round((income - expense) / income * 100) : 0;
        cards = new[]
        {
            new StatCard
            {
                Caption = "Balans", Value = Theme.Money(balance), Sub = "Bütün dövr üzrə qalıq",
                Icon = "\uE825", Accent = Theme.Primary, ValueColor = balance < 0 ? Theme.Expense : Theme.Text
            },
            new StatCard
            {
                Caption = "Bu ayın gəliri", Value = Theme.Money(income), Sub = Compare(income, prevIncome),
                Icon = "\uE74A", Accent = Theme.Income, ValueColor = Theme.Income
            },
            new StatCard
            {
                Caption = "Bu ayın xərci", Value = Theme.Money(expense), Sub = Compare(expense, prevExpense),
                Icon = "\uE74B", Accent = Theme.Expense, ValueColor = Theme.Expense
            },
            new StatCard
            {
                Caption = "Qənaət dərəcəsi", Value = income > 0 ? $"{savingRate}%" : "—",
                Sub = income > 0 ? "Bu ay gəlirin qalan hissəsi" : "Bu ay hələ gəlir yoxdur",
                Icon = "\uE73E", Accent = Theme.Accent,
                ValueColor = savingRate < 0 ? Theme.Expense : Theme.Text
            }
        };
        foreach (var c in cards) Controls.Add(c);

        // ===== Diaqramlar =====
        bars = new BarChart(StatsService.LastMonths(6));
        donut = new DonutChart(StatsService.ExpenseByCategory(monthStart, StatsService.MonthEnd(today)));
        Controls.Add(bars);
        Controls.Add(donut);

        // ===== Son əməliyyatlar =====
        var categories = TransactionService.GetCategories().ToDictionary(c => c.Id);
        var recentRows = StatsService.Recent(5)
            .Select(t => (t, categories.TryGetValue(t.CategoryId, out var c) ? c : null))
            .ToList();
        recent = new RecentList(recentRows);
        recent.ShowAllLink.Click += (_, _) => main.Navigate("transactions");
        Controls.Add(recent);
    }

    // Keçən ayla müqayisə: "+12% keçən aya görə"
    private static string Compare(decimal current, decimal previous)
    {
        if (previous == 0) return "Keçən ay məlumat yoxdur";
        int change = (int)Math.Round((current - previous) / previous * 100);
        return change >= 0 ? $"+{change}% keçən aya görə" : $"−{Math.Abs(change)}% keçən aya görə";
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

    // Pəncərənin eninə görə yerləşdirmə
    private void LayoutAll()
    {
        if (cards == null) return;
        float s = DeviceDpi / 96f;
        int gap = (int)(20 * s);
        int W = ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        if (W <= 0) return;
        int top = AutoScrollPosition.Y;   // sürüşdürmə nəzərə alınır

        // 1-ci sıra: 4 kart
        int cardW = (W - gap * 3) / 4, cardH = (int)(116 * s);
        for (int i = 0; i < cards.Length; i++)
            cards[i].Bounds = new Rectangle(i * (cardW + gap), top, cardW, cardH);

        // 2-ci sıra: sütun diaqramı (58%) + donut
        int y = top + cardH + gap;
        int chartH = (int)(330 * s);
        int barW = (int)((W - gap) * 0.58);
        bars.Bounds = new Rectangle(0, y, barW, chartH);
        donut.Bounds = new Rectangle(barW + gap, y, W - barW - gap, chartH);

        // 3-cü sıra: son əməliyyatlar
        y += chartH + gap;
        recent.Bounds = new Rectangle(0, y, W, (int)(recent.DesignHeight * s));
    }
}