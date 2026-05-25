using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Models.Health;

namespace FinanceHealthAPI.Models.Users;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Account> Accounts { get; set; } = new();
    public List<Budget> Budgets { get; set; } = new();
    public List<Goal> Goals { get; set; } = new();
    public List<HealthLog> HealthLogs { get; set; } = new();
}
