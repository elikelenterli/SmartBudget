using System.Text.RegularExpressions;
using SmartBudget.Data;
using SmartBudget.Models;

namespace SmartBudget.Services;

public static class CategoryService
{
    // Kateqoriyada neçə əməliyyat var
    public static int UsageCount(int categoryId) =>
        DataStore.Data.Transactions.Count(t => t.UserId == Session.UserId && t.CategoryId == categoryId);

    public static (bool ok, string message) Save(Category c)
    {
        c.Name = c.Name.Trim();
        if (c.Name.Length < 2) return (false, "Kateqoriyanın adını yazın (ən azı 2 simvol).");
        if (c.Name.Length > 30) return (false, "Ad 30 simvoldan uzun ola bilməz.");
        if (!Regex.IsMatch(c.ColorHex, "^#[0-9A-Fa-f]{6}$")) return (false, "Rəng seçin.");

        var data = DataStore.Data;
        bool duplicate = data.Categories.Any(x => x.UserId == Session.UserId && x.Id != c.Id &&
                                                  x.Type == c.Type &&
                                                  x.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase));
        if (duplicate) return (false, "Bu adda kateqoriya artıq var.");

        if (c.Id == 0)
        {
            c.Id = DataStore.NextId(data.Categories, x => x.Id);
            c.UserId = Session.UserId;
            data.Categories.Add(c);
        }
        else
        {
            var existing = data.Categories.FirstOrDefault(x => x.Id == c.Id && x.UserId == Session.UserId);
            if (existing == null) return (false, "Kateqoriya tapılmadı.");
            existing.Name = c.Name;
            existing.ColorHex = c.ColorHex;   // tip dəyişmir, çünki köhnə əməliyyatlar pozular
        }

        DataStore.Save();
        return (true, "");
    }

    public static (bool ok, string message) Delete(int categoryId)
    {
        int count = UsageCount(categoryId);
        if (count > 0)
            return (false, $"Bu kateqoriyada {count} əməliyyat var. Əvvəlcə onları silin və ya başqa kateqoriyaya keçirin.");

        var data = DataStore.Data;
        var category = data.Categories.FirstOrDefault(x => x.Id == categoryId && x.UserId == Session.UserId);
        if (category == null) return (false, "Kateqoriya tapılmadı.");

        data.Budgets.RemoveAll(b => b.CategoryId == categoryId && b.UserId == Session.UserId);
        data.Categories.Remove(category);
        DataStore.Save();
        return (true, "");
    }
}