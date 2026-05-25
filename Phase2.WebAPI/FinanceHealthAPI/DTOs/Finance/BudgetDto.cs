using System.ComponentModel.DataAnnotations;

namespace FinanceHealthAPI.DTOs.Finance;

public class CreateBudgetDto
{
    [Required] public Guid UserId { get; set; }
    [Required] public string Category { get; set; } = string.Empty;
    [Required, Range(1, double.MaxValue)] public decimal LimitAmount { get; set; }
    [Required] public DateTime Month { get; set; }
}

public class UpdateBudgetDto
{
    [Range(1, double.MaxValue)] public decimal? LimitAmount { get; set; }
    [Range(0, double.MaxValue)] public decimal? SpentAmount { get; set; }
}

public class BudgetResponseDto
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal LimitAmount { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal Remaining { get; set; }
    public bool IsExceeded { get; set; }
    public DateTime Month { get; set; }
}
