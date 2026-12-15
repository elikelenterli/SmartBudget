using SmartBudget.Data;
using SmartBudget.Models;

namespace SmartBudget.Services;

public static class DemoData
{
    public const string Username = "demo";
    public const string Password = "demo123";

    public static void EnsureDemoUser()
    {
        var data = DataStore.Data;
        if (data.Users.Any(u => u.Username.Equals(Username, StringComparison.OrdinalIgnoreCase))) return;

        // Qeydiyyat: hazır kateqoriyalar da yaranır
        var (ok, _) = AuthService.Register(Username, "Demo İstifadəçi", "demo@budcem.az", Password);
        if (!ok) return;

        var user = data.Users.First(u => u.Username == Username);
        var cat = data.Categories.Where(c => c.UserId == user.Id).ToDictionary(c => c.Name, c => c.Id);

        var rnd = new Random(2026);   // hər dəfə eyni nəticə
        var today = DateOnly.FromDateTime(DateTime.Today);
        var thisMonth = new DateOnly(today.Year, today.Month, 1);
        int nextId = DataStore.NextId(data.Transactions, t => t.Id);

        // Köməkçi: əməliyyat əlavə et (gələcək tarixləri buraxır)
        void Add(DateOnly date, string category, TransactionType type, decimal min, decimal max, string note)
        {
            if (date > today) return;
            decimal amount = Math.Round((decimal)rnd.NextDouble() * (max - min) + min, 0) + (rnd.Next(2) == 0 ? 0 : 0.50m);
            data.Transactions.Add(new Transaction
            {
                Id = nextId++,
                UserId = user.Id,
                CategoryId = cat[category],
                Type = type,
                Amount = amount,
                Date = date,
                Note = note,
                CreatedAt = date.ToDateTime(new TimeOnly(12, 0))
            });
        }

        DateOnly Day(DateOnly month, int day) =>
            month.AddDays(Math.Min(day, DateTime.DaysInMonth(month.Year, month.Month)) - 1);

        string Pick(params string[] options) => options[rnd.Next(options.Length)];

        for (int i = 5; i >= 0; i--)
        {
            var m = thisMonth.AddMonths(-i);

            // ===== Gəlirlər =====
            Add(Day(m, 1), "Maaş", TransactionType.Income, 1450, 1550, "Aylıq maaş");
            if (i % 2 == 0) Add(Day(m, 15), "Əlavə gəlir", TransactionType.Income, 150, 320, Pick("Frilans layihə", "Dərs vermək", "Tərcümə işi"));
            if (i == 3) Add(Day(m, 20), "Hədiyyə", TransactionType.Income, 100, 200, "Ad günü hədiyyəsi");

            // ===== Xərclər =====
            Add(Day(m, 5), "Kommunal", TransactionType.Expense, 75, 125, "İşıq, qaz, su");
            Add(Day(m, 6), "Kommunal", TransactionType.Expense, 25, 30, "İnternet");

            foreach (int d in new[] { 3, 10, 17, 24 })
                Add(Day(m, d), "Ərzaq", TransactionType.Expense, 40, 85, Pick("Həftəlik bazarlıq", "Supermarket", "Bazar", "Meyvə-tərəvəz"));

            for (int k = 0; k < 6; k++)
                Add(Day(m, 2 + k * 5), "Nəqliyyat", TransactionType.Expense, 3, 14, Pick("Taksi", "Metro kartı", "Avtobus", "Benzin"));

            for (int k = 0; k < 2; k++)
                Add(Day(m, 8 + k * 12), "Əyləncə", TransactionType.Expense, 15, 55, Pick("Kino", "Kafe", "Dostlarla şam yeməyi", "Konsert bileti"));

            if (rnd.Next(2) == 0) Add(Day(m, 12), "Sağlamlıq", TransactionType.Expense, 20, 70, Pick("Aptek", "Həkim müayinəsi", "Vitaminlər"));
            if (i % 2 == 1) Add(Day(m, 18), "Geyim", TransactionType.Expense, 60, 180, Pick("Ayaqqabı", "Pencək", "Köynək"));
            if (i % 3 == 0) Add(Day(m, 9), "Təhsil", TransactionType.Expense, 30, 90, Pick("Kitablar", "Onlayn kurs"));
            Add(Day(m, 26), "Digər", TransactionType.Expense, 10, 40, Pick("Telefon balansı", "Hədiyyə almaq", "Məişət əşyaları"));
        }

        // ===== Bu ayın büdcə limitləri =====
        int budgetId = DataStore.NextId(data.Budgets, b => b.Id);
        foreach (var (name, limit) in new[] { ("Ərzaq", 300m), ("Nəqliyyat", 60m), ("Kommunal", 150m), ("Əyləncə", 80m), ("Geyim", 150m) })
        {
            data.Budgets.Add(new Budget
            {
                Id = budgetId++,
                UserId = user.Id,
                CategoryId = cat[name],
                Year = thisMonth.Year,
                Month = thisMonth.Month,
                Limit = limit
            });
        }

        DataStore.Save();
    }
}