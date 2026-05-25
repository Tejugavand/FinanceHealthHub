using System.ComponentModel.DataAnnotations;

namespace FinanceHealthAPI.DTOs.Health;

public class CreateHealthLogDto
{
    [Required] public Guid UserId { get; set; }
    [Required] public DateTime Date { get; set; }
    [Range(0, 10000)] public int CaloriesBurned { get; set; }
    [Range(0, 10000)] public int CaloriesConsumed { get; set; }
    [Range(0, 20)] public double WaterIntakeLiters { get; set; }
    [Range(0, 24)] public double SleepHours { get; set; }
    public string ExerciseType { get; set; } = string.Empty;
    [Range(0, 1440)] public int ExerciseDurationMinutes { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class UpdateHealthLogDto
{
    [Range(0, 10000)] public int? CaloriesBurned { get; set; }
    [Range(0, 10000)] public int? CaloriesConsumed { get; set; }
    [Range(0, 20)] public double? WaterIntakeLiters { get; set; }
    [Range(0, 24)] public double? SleepHours { get; set; }
    public string? ExerciseType { get; set; }
    [Range(0, 1440)] public int? ExerciseDurationMinutes { get; set; }
    public string? Notes { get; set; }
}

public class HealthLogResponseDto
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
