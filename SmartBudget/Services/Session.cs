using SmartBudget.Models;

namespace SmartBudget.Services;

public static class Session
{
    public static User? CurrentUser { get; set; }

    public static int UserId => CurrentUser?.Id ?? 0;
}