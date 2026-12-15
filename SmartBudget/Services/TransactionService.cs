using SmartBudget.Data;
using SmartBudget.Models;

namespace SmartBudget.Services;

public static class TransactionService
{
    // İstifadəçinin kateqoriyaları (istəyə görə tipə görə)
    public static List<Category> GetCategories(TransactionType? type = null) =>
        DataStore.Data.Categories
            .Where(c => c.UserId == Session.UserId && (type == null || c.Type == type))
            .OrderBy(c => c.Name)
            .ToList();

    public static Category? GetCategory(int id) =>
        DataStore.Data.Categories.FirstOrDefault(c => c.Id == id && c.UserId == Session.UserId);

    // Tarix aralığı, tip və axtarış sözünə görə əməliyyatlar (yenilər yuxarıda)
    public static List<Transaction> Query(DateOnly from, DateOnly to, TransactionType? type, string search)
    {
        search = search.Trim();
        var categories = GetCategories().ToDictionary(c => c.Id, c => c.Name);

        return DataStore.Data.Transactions
            .Where(t => t.UserId == Session.UserId && t.Date >= from && t.Date <= to)
            .Where(t => type == null || t.Type == type)
            .Where(t => search == ""
                     || t.Note.Contains(search, StringComparison.OrdinalIgnoreCase)
                     || (categories.TryGetValue(t.CategoryId, out var name) && name.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAt)
            .ToList();
    }

    public static Transaction? Get(int id) =>
        DataStore.Data.Transactions.FirstOrDefault(t => t.Id == id && t.UserId == Session.UserId);

    public static (bool ok, string message) Save(Transaction t)
    {
        t.Note = t.Note.Trim();

        if (t.Amount <= 0) return (false, "Məbləğ 0-dan böyük olmalıdır.");
        if (t.Amount > 1_000_000_000) return (false, "Məbləğ çox böyükdür.");
        if (t.Note.Length > 200) return (false, "Qeyd 200 simvoldan uzun ola bilməz.");

        var category = GetCategory(t.CategoryId);
        if (category == null) return (false, "Kateqoriya seçin.");
        if (category.Type != t.Type) return (false, "Kateqoriya əməliyyatın tipinə uyğun deyil.");

        var data = DataStore.Data;
        if (t.Id == 0)
        {
            t.Id = DataStore.NextId(data.Transactions, x => x.Id);
            t.UserId = Session.UserId;
            t.CreatedAt = DateTime.Now;
            data.Transactions.Add(t);
        }
        else
        {
            var existing = Get(t.Id);
            if (existing == null) return (false, "Əməliyyat tapılmadı.");
            existing.Type = t.Type;
            existing.Amount = t.Amount;
            existing.CategoryId = t.CategoryId;
            existing.Date = t.Date;
            existing.Note = t.Note;
        }

        DataStore.Save();
        return (true, "");
    }

    public static void Delete(int id)
    {
        var t = Get(id);
        if (t == null) return;
        DataStore.Data.Transactions.Remove(t);
        DataStore.Save();
    }
}