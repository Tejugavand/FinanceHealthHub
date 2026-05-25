using FinanceHealthAPI.Models.Users;

namespace FinanceHealthAPI.Models.Goals;

public class Goal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GoalType Type { get; set; }
    public decimal TargetValue { get; set; }
    public decimal CurrentValue { get; set; } = 0;
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public bool IsCompleted => CurrentValue >= TargetValue;
    public double ProgressPercent =>
        TargetValue == 0 ? 0 : Math.Min(100, (double)(CurrentValue / TargetValue) * 100);
}
