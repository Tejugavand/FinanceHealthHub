using FinanceHealthAPI.DTOs.Health;
using FinanceHealthAPI.Models.Health;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HealthLogsController : ControllerBase
{
    private readonly HealthLogService _healthLogService;
    public HealthLogsController(HealthLogService healthLogService) => _healthLogService = healthLogService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok((await _healthLogService.GetAllAsync()).Select(ToDto));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var log = await _healthLogService.GetByIdAsync(id);
        if (log == null) return NotFound(new { message = "Health log not found." });
        return Ok(ToDto(log));
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId) =>
        Ok((await _healthLogService.GetByUserIdAsync(userId)).Select(ToDto));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHealthLogDto dto)
    {
        var log = new HealthLog
        {
            UserId = dto.UserId, Date = dto.Date, CaloriesBurned = dto.CaloriesBurned,
            CaloriesConsumed = dto.CaloriesConsumed, WaterIntakeLiters = dto.WaterIntakeLiters,
            SleepHours = dto.SleepHours, ExerciseType = dto.ExerciseType,
            ExerciseDurationMinutes = dto.ExerciseDurationMinutes, Notes = dto.Notes
        };
        await _healthLogService.CreateAsync(log);
        return CreatedAtAction(nameof(GetById), new { id = log.Id }, ToDto(log));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateHealthLogDto dto)
    {
        var updated = await _healthLogService.UpdateAsync(id, log =>
        {
            if (dto.CaloriesBurned.HasValue) log.CaloriesBurned = dto.CaloriesBurned.Value;
            if (dto.CaloriesConsumed.HasValue) log.CaloriesConsumed = dto.CaloriesConsumed.Value;
            if (dto.WaterIntakeLiters.HasValue) log.WaterIntakeLiters = dto.WaterIntakeLiters.Value;
            if (dto.SleepHours.HasValue) log.SleepHours = dto.SleepHours.Value;
            if (dto.ExerciseType != null) log.ExerciseType = dto.ExerciseType;
            if (dto.ExerciseDurationMinutes.HasValue) log.ExerciseDurationMinutes = dto.ExerciseDurationMinutes.Value;
            if (dto.Notes != null) log.Notes = dto.Notes;
        });
        if (!updated) return NotFound(new { message = "Health log not found." });
        return Ok(ToDto((await _healthLogService.GetByIdAsync(id))!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await _healthLogService.DeleteAsync(id)) return NotFound(new { message = "Health log not found." });
        return NoContent();
    }

    private static HealthLogResponseDto ToDto(HealthLog l) => new()
    {
        Id = l.Id, Date = l.Date, CaloriesBurned = l.CaloriesBurned, CaloriesConsumed = l.CaloriesConsumed,
        WaterIntakeLiters = l.WaterIntakeLiters, SleepHours = l.SleepHours,
        ExerciseType = l.ExerciseType, ExerciseDurationMinutes = l.ExerciseDurationMinutes, Notes = l.Notes
    };
}
