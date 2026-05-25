using FinanceHealthAPI.DTOs.Goals;
using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GoalsController : ControllerBase
{
    private readonly GoalService _goalService;
    public GoalsController(GoalService goalService) => _goalService = goalService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok((await _goalService.GetAllAsync()).Select(ToDto));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var goal = await _goalService.GetByIdAsync(id);
        if (goal == null) return NotFound(new { message = "Goal not found." });
        return Ok(ToDto(goal));
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId) =>
        Ok((await _goalService.GetByUserIdAsync(userId)).Select(ToDto));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGoalDto dto)
    {
        var goal = new Goal
        {
            UserId = dto.UserId, Title = dto.Title, Description = dto.Description,
            Type = dto.Type, TargetValue = dto.TargetValue, Deadline = dto.Deadline
        };
        await _goalService.CreateAsync(goal);
        return CreatedAtAction(nameof(GetById), new { id = goal.Id }, ToDto(goal));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGoalDto dto)
    {
        var updated = await _goalService.UpdateAsync(id, dto.Title, dto.Description, dto.CurrentValue, dto.Deadline);
        if (!updated) return NotFound(new { message = "Goal not found." });
        return Ok(ToDto((await _goalService.GetByIdAsync(id))!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await _goalService.DeleteAsync(id)) return NotFound(new { message = "Goal not found." });
        return NoContent();
    }

    private static GoalResponseDto ToDto(Goal g) => new()
    {
        Id = g.Id, Title = g.Title, Description = g.Description, Type = g.Type,
        TargetValue = g.TargetValue, CurrentValue = g.CurrentValue,
        ProgressPercent = g.ProgressPercent, IsCompleted = g.IsCompleted,
        Deadline = g.Deadline, CreatedAt = g.CreatedAt
    };
}
