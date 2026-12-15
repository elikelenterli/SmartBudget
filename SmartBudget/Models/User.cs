namespace SmartBudget.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // parolun özü yox, hash-i saxlanılır
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}