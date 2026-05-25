using System.ComponentModel.DataAnnotations;
using FinanceHealthAPI.Models.Finance;

namespace FinanceHealthAPI.DTOs.Finance;

public class DepositWithdrawDto
{
    [Required]
    public Guid AccountId { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;
}

public class TransferDto
{
    [Required] public Guid FromAccountId { get; set; }
    [Required] public Guid ToAccountId { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }
}

public class TransactionResponseDto
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
