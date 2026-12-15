using SmartBudget.Models;

namespace SmartBudget.Data;

public class AppData
{
    public List<User> Users { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
    public List<Budget> Budgets { get; set; } = new();
}