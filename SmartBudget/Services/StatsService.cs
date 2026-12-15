using System.Globalization;
using SmartBudget.Data;
using SmartBudget.Models;
using SmartBudget.UI;

namespace SmartBudget.Services;

public static class StatsService
{
    private static readonly CultureInfo Az = new("az-Latn-AZ");

    private static IEnumerable<Transaction> Mine =>
        DataStore.Data.Transactions.Where(t => t.UserId == Session.UserId);

    public static DateOnly MonthStart(DateOnly d) => new(d.Year, d.Month, 1);
    public static DateOnly MonthEnd(DateOnly d) => MonthStart(d).AddMonths(1).AddDays(-1);

    // Verilən dövr üzrə gəlir və xərc cəmi
    public static (decimal income, decimal expense) Totals(DateOnly from, DateOnly to)
    {
        var items = Mine.Where(t => t.Date >= from && t.Date <= to).ToList();
        return (items.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
                items.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount));
    }

    // Bütün vaxt üzrə balans
    public static decimal Balance() =>
        Mine.Sum(t => t.Type == TransactionType.Income ? t.Amount : -t.Amount);

    // Son N ay: ayın qısa adı, gəlir, xərc (köhnədən yeniyə)
    public static List<(string label, decimal income, decimal expense)> LastMonths(int count)
    {
        var result = new List<(string, decimal, decimal)>();
        var current = MonthStart(DateOnly.FromDateTime(DateTime.Today));
        for (int i = count - 1; i >= 0; i--)
        {
            var m = current.AddMonths(-i);
            var (inc, exp) = Totals(m, MonthEnd(m));
            result.Add((m.ToString("MMM", Az), inc, exp));
        }
        return result;
    }

    // Dövr üzrə xərclər kateqoriyalara görə (böyükdən kiçiyə)
    public static List<(string name, decimal amount, Color color)> ExpenseByCategory(DateOnly from, DateOnly to)
    {
        var categories = DataStore.Data.Categories.Where(c => c.UserId == Session.UserId).ToDictionary(c => c.Id);
        return Mine.Where(t => t.Type == TransactionType.Expense && t.Date >= from && t.Date <= to)
            .GroupBy(t => t.CategoryId)
            .Select(g =>
            {
                categories.TryGetValue(g.Key, out var c);
                return (c?.Name ?? "Kateqoriyasız", g.Sum(t => t.Amount), c != null ? Theme.FromHex(c.ColorHex) : Theme.Muted);
            })
            .OrderByDescending(x => x.Item2)
            .ToList();
    }

    // Son əməliyyatlar
    public static List<Transaction> Recent(int count) =>
        Mine.OrderByDescending(t => t.Date).ThenByDescending(t => t.CreatedAt).Take(count).ToList();
}