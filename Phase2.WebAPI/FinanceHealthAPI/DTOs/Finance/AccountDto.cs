using System.ComponentModel.DataAnnotations;

namespace FinanceHealthAPI.DTOs.Finance;

public class CreateAccountDto
{
    [Required] public Guid UserId { get; set; }
    [Required, MinLength(2)] public string OwnerName { get; set; } = string.Empty;
}

public class AccountResponseDto
{
    public Guid Id { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}
