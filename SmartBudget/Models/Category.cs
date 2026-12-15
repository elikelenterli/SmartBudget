namespace SmartBudget.Models;

public class Category
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public string ColorHex { get; set; } = "#C08552";   // diaqramlarda istifadə olunan rəng
}