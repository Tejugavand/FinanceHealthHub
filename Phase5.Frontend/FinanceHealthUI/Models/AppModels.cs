namespace FinanceHealthUI.Models;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class UserModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AccountModel
{
    public Guid Id { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TransactionModel
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class BudgetModel
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal LimitAmount { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal Remaining { get; set; }
    public bool IsExceeded { get; set; }
    public DateTime Month { get; set; }
}

public class GoalModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal TargetValue { get; set; }
    public decimal CurrentValue { get; set; }
    public double ProgressPercent { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class HealthLogModel
{
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public int CaloriesBurned { get; set; }
    public int CaloriesConsumed { get; set; }
    public double WaterIntakeLiters { get; set; }
    public double SleepHours { get; set; }
    public string ExerciseType { get; set; } = string.Empty;
    public int ExerciseDurationMinutes { get; set; }
    public string Notes { get; set; } = string.Empty;
}
