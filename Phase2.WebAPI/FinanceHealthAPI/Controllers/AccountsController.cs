using FinanceHealthAPI.DTOs.Finance;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;
    public AccountsController(AccountService accountService) => _accountService = accountService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await _accountService.GetAllAsync()).Select(a => new AccountResponseDto
        {
            Id = a.Id, OwnerName = a.OwnerName, AccountNumber = a.AccountNumber, Balance = a.Balance, CreatedAt = a.CreatedAt
        }));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var a = await _accountService.GetByIdAsync(id);
        if (a == null) return NotFound(new { message = "Account not found." });
        return Ok(new AccountResponseDto { Id = a.Id, OwnerName = a.OwnerName, AccountNumber = a.AccountNumber, Balance = a.Balance, CreatedAt = a.CreatedAt });
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId) =>
        Ok((await _accountService.GetByUserIdAsync(userId)).Select(a => new AccountResponseDto
        {
            Id = a.Id, OwnerName = a.OwnerName, AccountNumber = a.AccountNumber, Balance = a.Balance, CreatedAt = a.CreatedAt
        }));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountDto dto)
    {
        var a = await _accountService.CreateAsync(dto.OwnerName, dto.UserId);
        return CreatedAtAction(nameof(GetById), new { id = a.Id },
            new AccountResponseDto { Id = a.Id, OwnerName = a.OwnerName, AccountNumber = a.AccountNumber, Balance = a.Balance, CreatedAt = a.CreatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await _accountService.DeleteAsync(id)) return NotFound(new { message = "Account not found." });
        return NoContent();
    }
}
