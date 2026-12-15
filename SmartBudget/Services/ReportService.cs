using System.Globalization;
using System.Text;
using SmartBudget.Data;
using SmartBudget.Models;
using SmartBudget.UI;

namespace SmartBudget.Services;

public class CategoryStat
{
    public string Name { get; set; } = "";
    public Color Color { get; set; }
    public decimal Amount { get; set; }
    public int Count { get; set; }
    public double Percent { get; set; }
}

public class ReportData
{
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
    public int Count { get; set; }
    public decimal AvgDailyExpense { get; set; }
    public Transaction? Biggest { get; set; }
    public string BiggestCategory { get; set; } = "";
    public List<CategoryStat> ExpenseByCategory { get; set; } = new();
    public List<CategoryStat> IncomeByCategory { get; set; } = new();
}

public static class ReportService
{
    private static IEnumerable<Transaction> Mine =>
        DataStore.Data.Transactions.Where(t => t.UserId == Session.UserId);

    // Dövrün başlanğıc və son tarixi
    public static (DateOnly from, DateOnly to) Period(string key)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        return key switch
        {
            "lastMonth" => (monthStart.AddMonths(-1), monthStart.AddDays(-1)),
            "3months" => (monthStart.AddMonths(-2), monthStart.AddMonths(1).AddDays(-1)),
            "year" => (new DateOnly(today.Year, 1, 1), new DateOnly(today.Year, 12, 31)),
            "all" => (Mine.Any() ? Mine.Min(t => t.Date) : today, Mine.Any() && Mine.Max(t => t.Date) > today ? Mine.Max(t => t.Date) : today),
            _ => (monthStart, monthStart.AddMonths(1).AddDays(-1))
        };
    }

    public static ReportData Build(DateOnly from, DateOnly to)
    {
        var items = Mine.Where(t => t.Date >= from && t.Date <= to).ToList();
        var categories = DataStore.Data.Categories.Where(c => c.UserId == Session.UserId).ToDictionary(c => c.Id);

        var data = new ReportData
        {
            Income = items.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
            Expense = items.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount),
            Count = items.Count
        };

        // Orta gündəlik xərc: dövrün bugünə qədər olan günləri üzrə
        var today = DateOnly.FromDateTime(DateTime.Today);
        var end = to < today ? to : today;
        int days = end >= from ? end.DayNumber - from.DayNumber + 1 : to.DayNumber - from.DayNumber + 1;
        data.AvgDailyExpense = days > 0 ? Math.Round(data.Expense / days, 2) : 0;

        // Ən böyük xərc
        data.Biggest = items.Where(t => t.Type == TransactionType.Expense).OrderByDescending(t => t.Amount).FirstOrDefault();
        if (data.Biggest != null && categories.TryGetValue(data.Biggest.CategoryId, out var bc))
            data.BiggestCategory = bc.Name;

        data.ExpenseByCategory = ByCategory(items, TransactionType.Expense, categories, data.Expense);
        data.IncomeByCategory = ByCategory(items, TransactionType.Income, categories, data.Income);
        return data;
    }

    private static List<CategoryStat> ByCategory(List<Transaction> items, TransactionType type,
                                                 Dictionary<int, Category> categories, decimal total) =>
        items.Where(t => t.Type == type)
            .GroupBy(t => t.CategoryId)
            .Select(g =>
            {
                categories.TryGetValue(g.Key, out var c);
                decimal sum = g.Sum(t => t.Amount);
                return new CategoryStat
                {
                    Name = c?.Name ?? "Kateqoriyasız",
                    Color = c != null ? Theme.FromHex(c.ColorHex) : Theme.Muted,
                    Amount = sum,
                    Count = g.Count(),
                    Percent = total > 0 ? (double)(sum / total) * 100 : 0
                };
            })
            .OrderByDescending(x => x.Amount)
            .ToList();

    // CSV: Excel Azərbaycan hərflərini düzgün göstərsin deyə UTF-8 (BOM ilə), ayırıcı ";"
    public static int ExportCsv(string path, DateOnly from, DateOnly to)
    {
        var categories = DataStore.Data.Categories.Where(c => c.UserId == Session.UserId).ToDictionary(c => c.Id, c => c.Name);
        var items = Mine.Where(t => t.Date >= from && t.Date <= to).OrderBy(t => t.Date).ThenBy(t => t.CreatedAt).ToList();

        var sb = new StringBuilder();
        sb.AppendLine("Tarix;Tip;Kateqoriya;Məbləğ (₼);Qeyd");
        foreach (var t in items)
        {
            sb.AppendLine(string.Join(";",
                t.Date.ToString("dd.MM.yyyy"),
                t.Type == TransactionType.Income ? "Gəlir" : "Xərc",
                Escape(categories.GetValueOrDefault(t.CategoryId, "")),
                // Kompüterin regional ayarına uyğun onluq ayırıcı ki, Excel rəqəm kimi tanısın
                (t.Type == TransactionType.Income ? t.Amount : -t.Amount).ToString("0.00", CultureInfo.CurrentCulture),
                Escape(t.Note)));
        }

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        return items.Count;
    }

    // Mətndə ";" və ya dırnaq varsa, CSV qaydasına görə dırnağa alınır
    private static string Escape(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}