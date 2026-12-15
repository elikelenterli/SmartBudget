namespace SmartBudget.Models;

public class Budget
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }       // 1–12
    public decimal Limit { get; set; }   // məsələn, ayda 300 ₼
}