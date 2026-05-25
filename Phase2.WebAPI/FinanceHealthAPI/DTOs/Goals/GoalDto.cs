using System.ComponentModel.DataAnnotations;
using FinanceHealthAPI.Models.Goals;

namespace FinanceHealthAPI.DTOs.Goals;

public class CreateGoalDto
{
    [Required] public Guid UserId { get; set; }
    [Required, MinLength(2)] public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [Required] public GoalType Type { get; set; }
    [Required, Range(0.01, double.MaxValue)] public decimal TargetValue { get; set; }
    [Required] public DateTime Deadline { get; set; }
}

public class UpdateGoalDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    [Range(0, double.MaxValue)] public decimal? CurrentValue { get; set; }
    public DateTime? Deadline { get; set; }
}

public class GoalResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GoalType Type { get; set; }
    public decimal TargetValue { get; set; }
    public decimal CurrentValue { get; set; }
    public double ProgressPercent { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
}
