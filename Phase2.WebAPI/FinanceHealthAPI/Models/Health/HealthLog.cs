using FinanceHealthAPI.Models.Users;

namespace FinanceHealthAPI.Models.Health;

public class HealthLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public int CaloriesBurned { get; set; }
    public int CaloriesConsumed { get; set; }
    public double WaterIntakeLiters { get; set; }
    public double SleepHours { get; set; }
    public string ExerciseType { get; set; } = string.Empty;
    public int ExerciseDurationMinutes { get; set; }
    public string Notes { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
