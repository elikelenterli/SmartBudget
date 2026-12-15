using SmartBudget.Data;
using SmartBudget.Models;

namespace SmartBudget.Services;

// Bir kateqoriyanın ay üzrə vəziyyəti
public class BudgetLine
{
    public Category Category { get; set; } = null!;
    public decimal? Limit { get; set; }   // null = limit yoxdur
    public decimal Spent { get; set; }

    public double Percent => Limit is decimal l && l > 0 ? (double)(Spent / l) * 100 : 0;
}

public static class BudgetService
{
    private static IEnumerable<Budget> MyBudgets =>
        DataStore.Data.Budgets.Where(b => b.UserId == Session.UserId);

    // Ayın bütün xərc kateqoriyaları: limit və xərclənən məbləğ
    public static List<BudgetLine> GetMonth(int year, int month)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);

        var spent = DataStore.Data.Transactions
            .Where(t => t.UserId == Session.UserId && t.Type == TransactionType.Expense && t.Date >= from && t.Date <= to)
            .GroupBy(t => t.CategoryId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

        var limits = MyBudgets.Where(b => b.Year == year && b.Month == month)
            .ToDictionary(b => b.CategoryId, b => b.Limit);

        return TransactionService.GetCategories(TransactionType.Expense)
            .Select(c => new BudgetLine
            {
                Category = c,
                Limit = limits.TryGetValue(c.Id, out var l) ? l : null,
                Spent = spent.GetValueOrDefault(c.Id)
            })
            .OrderByDescending(x => x.Limit != null)     // limitlilər yuxarıda
            .ThenByDescending(x => x.Percent)
            .ThenBy(x => x.Category.Name)
            .ToList();
    }

    public static (bool ok, string message) SetLimit(int categoryId, int year, int month, decimal limit)
    {
        if (limit <= 0) return (false, "Limit 0-dan böyük olmalıdır.");
        if (limit > 1_000_000_000) return (false, "Limit çox böyükdür.");

        var budget = MyBudgets.FirstOrDefault(b => b.CategoryId == categoryId && b.Year == year && b.Month == month);
        if (budget == null)
        {
            DataStore.Data.Budgets.Add(new Budget
            {
                Id = DataStore.NextId(DataStore.Data.Budgets, b => b.Id),
                UserId = Session.UserId,
                CategoryId = categoryId,
                Year = year,
                Month = month,
                Limit = Math.Round(limit, 2)
            });
        }
        else budget.Limit = Math.Round(limit, 2);

        DataStore.Save();
        return (true, "");
    }

    public static void RemoveLimit(int categoryId, int year, int month)
    {
        var budget = MyBudgets.FirstOrDefault(b => b.CategoryId == categoryId && b.Year == year && b.Month == month);
        if (budget == null) return;
        DataStore.Data.Budgets.Remove(budget);
        DataStore.Save();
    }

    // Keçən ayın limitlərini bu aya köçür (artıq limiti olanlara toxunmur)
    public static int CopyFromPreviousMonth(int year, int month)
    {
        var prev = new DateOnly(year, month, 1).AddMonths(-1);
        var current = MyBudgets.Where(b => b.Year == year && b.Month == month).Select(b => b.CategoryId).ToHashSet();
        var toCopy = MyBudgets.Where(b => b.Year == prev.Year && b.Month == prev.Month && !current.Contains(b.CategoryId)).ToList();

        int nextId = DataStore.NextId(DataStore.Data.Budgets, b => b.Id);
        foreach (var b in toCopy)
        {
            DataStore.Data.Budgets.Add(new Budget
            {
                Id = nextId++,
                UserId = Session.UserId,
                CategoryId = b.CategoryId,
                Year = year,
                Month = month,
                Limit = b.Limit
            });
        }
        if (toCopy.Count > 0) DataStore.Save();
        return toCopy.Count;
    }

    // Xərc əlavə ediləndən sonra yoxlama: limit varsa (limit, xərclənən), yoxdursa null
    public static (decimal limit, decimal spent)? Check(int categoryId, DateOnly date)
    {
        var line = GetMonth(date.Year, date.Month).FirstOrDefault(x => x.Category.Id == categoryId);
        return line?.Limit is decimal l ? (l, line.Spent) : null;
    }
}