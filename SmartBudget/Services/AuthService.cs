using System.Text.RegularExpressions;
using SmartBudget.Data;
using SmartBudget.Models;

namespace SmartBudget.Services;

public static class AuthService
{
    // Yeni istifadəçi üçün hazır kateqoriyalar (ad, tip, rəng)
    private static readonly (string name, TransactionType type, string color)[] DefaultCategories =
 {
        ("Ərzaq",       TransactionType.Expense, "#C08552"),
        ("Nəqliyyat",   TransactionType.Expense, "#5B7A99"),
        ("Kommunal",    TransactionType.Expense, "#D9A441"),
        ("Əyləncə",     TransactionType.Expense, "#8E5E8C"),
        ("Sağlamlıq",   TransactionType.Expense, "#C0453A"),
        ("Geyim",       TransactionType.Expense, "#D4836B"),
        ("Təhsil",      TransactionType.Expense, "#4F6D7A"),
        ("Digər",       TransactionType.Expense, "#9C8B7A"),
        ("Maaş",        TransactionType.Income,  "#5E8C4A"),
        ("Təqaüd",      TransactionType.Income,  "#7FA36B"),
        ("Əlavə gəlir", TransactionType.Income,  "#A3B86C"),
        ("Hədiyyə",     TransactionType.Income,  "#6F4E37"),
    };
    public static User? Login(string username, string password)
    {
        var user = DataStore.Data.Users.FirstOrDefault(u =>
            u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));

        if (user == null || !PasswordHasher.Verify(password, user.PasswordHash)) return null;
        return user;
    }

    public static (bool ok, string message) Register(string username, string fullName, string email, string password)
    {
        username = username.Trim();
        fullName = fullName.Trim();
        email = email.Trim();

        // ===== Yoxlamalar =====
        if (fullName.Length < 3)
            return (false, "Ad və soyadı daxil edin.");
        if (!Regex.IsMatch(username, @"^[A-Za-z0-9_]{3,30}$"))
            return (false, "İstifadəçi adı 3–30 simvol olmalı, yalnız ingilis hərfləri, rəqəm və _ ola bilər.");
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return (false, "E-poçt ünvanı düzgün deyil.");
        if (password.Length < 6)
            return (false, "Parol ən azı 6 simvol olmalıdır.");

        var data = DataStore.Data;
        if (data.Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            return (false, "Bu istifadəçi adı artıq tutulub.");

        // ===== İstifadəçi =====
        var user = new User
        {
            Id = DataStore.NextId(data.Users, u => u.Id),
            Username = username,
            FullName = fullName,
            Email = email,
            PasswordHash = PasswordHasher.Hash(password),
            CreatedAt = DateTime.Now
        };
        data.Users.Add(user);

        // ===== Hazır kateqoriyalar =====
        int nextId = DataStore.NextId(data.Categories, c => c.Id);
        foreach (var (name, type, color) in DefaultCategories)
        {
            data.Categories.Add(new Category
            {
                Id = nextId++,
                UserId = user.Id,
                Name = name,
                Type = type,
                ColorHex = color
            });
        }

        DataStore.Save();
        return (true, "");
    }
}