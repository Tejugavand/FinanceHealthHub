using FinanceHealthAPI.Models.Users;

namespace FinanceHealthAPI.Models.Finance;

public class Budget
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal LimitAmount { get; set; }
    public decimal SpentAmount { get; set; } = 0;
    public DateTime Month { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public decimal Remaining => LimitAmount - SpentAmount;
    public bool IsExceeded => SpentAmount > LimitAmount;
}
