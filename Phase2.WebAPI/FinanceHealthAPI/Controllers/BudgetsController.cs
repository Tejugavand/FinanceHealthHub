using FinanceHealthAPI.DTOs.Finance;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetsController : ControllerBase
{
    private readonly BudgetService _budgetService;
    public BudgetsController(BudgetService budgetService) => _budgetService = budgetService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok((await _budgetService.GetAllAsync()).Select(ToDto));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var b = await _budgetService.GetByIdAsync(id);
        if (b == null) return NotFound(new { message = "Budget not found." });
        return Ok(ToDto(b));
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId) =>
        Ok((await _budgetService.GetByUserIdAsync(userId)).Select(ToDto));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBudgetDto dto)
    {
        var b = await _budgetService.CreateAsync(dto.UserId, dto.Category, dto.LimitAmount, dto.Month);
        return CreatedAtAction(nameof(GetById), new { id = b.Id }, ToDto(b));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBudgetDto dto)
    {
        if (!await _budgetService.UpdateAsync(id, dto.LimitAmount, dto.SpentAmount))
            return NotFound(new { message = "Budget not found." });
        return Ok(ToDto((await _budgetService.GetByIdAsync(id))!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await _budgetService.DeleteAsync(id)) return NotFound(new { message = "Budget not found." });
        return NoContent();
    }

    private static BudgetResponseDto ToDto(Models.Finance.Budget b) => new()
    {
        Id = b.Id, Category = b.Category, LimitAmount = b.LimitAmount,
        SpentAmount = b.SpentAmount, Remaining = b.Remaining, IsExceeded = b.IsExceeded, Month = b.Month
    };
}
