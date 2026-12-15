namespace SmartBudget.Models;

public class Transaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }      // həmişə müsbət; gəlir və ya xərc olduğunu Type göstərir
    public DateOnly Date { get; set; }       // yalnız tarix, saatsız
    public string Note { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}