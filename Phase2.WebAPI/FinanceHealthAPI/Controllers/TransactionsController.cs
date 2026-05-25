using FinanceHealthAPI.DTOs.Finance;
using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _transactionService;
    public TransactionsController(TransactionService transactionService) => _transactionService = transactionService;

    [HttpGet("history/{accountId}")]
    public async Task<IActionResult> GetHistory(Guid accountId) =>
        Ok((await _transactionService.GetHistoryAsync(accountId)).Select(ToDto));

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositWithdrawDto dto)
    {
        var (ok, msg, tx) = await _transactionService.DepositAsync(dto.AccountId, dto.Amount, dto.Description);
        if (!ok) return BadRequest(new { message = msg });
        return Ok(new { message = msg, transaction = ToDto(tx!) });
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] DepositWithdrawDto dto)
    {
        var (ok, msg, tx) = await _transactionService.WithdrawAsync(dto.AccountId, dto.Amount, dto.Description);
        if (!ok) return BadRequest(new { message = msg });
        return Ok(new { message = msg, transaction = ToDto(tx!) });
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferDto dto)
    {
        var (ok, msg) = await _transactionService.TransferAsync(dto.FromAccountId, dto.ToAccountId, dto.Amount);
        if (!ok) return BadRequest(new { message = msg });
        return Ok(new { message = msg });
    }

    private static TransactionResponseDto ToDto(Transaction t) => new()
    {
        Id = t.Id, AccountId = t.AccountId, Type = t.Type, Amount = t.Amount, Description = t.Description, CreatedAt = t.CreatedAt
    };
}
