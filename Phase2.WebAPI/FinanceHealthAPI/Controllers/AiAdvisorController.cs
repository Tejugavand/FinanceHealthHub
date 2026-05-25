using System.Security.Claims;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiAdvisorController : ControllerBase
{
    private readonly AiAdvisorService _aiService;
    public AiAdvisorController(AiAdvisorService aiService) => _aiService = aiService;

    [HttpGet("finance")]
    public async Task<IActionResult> GetFinanceAdvice()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        var advice = await _aiService.GetFinanceAdviceAsync(userId.Value);
        return Ok(new { advice });
    }

    [HttpGet("health")]
    public async Task<IActionResult> GetHealthAdvice()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        var advice = await _aiService.GetHealthAdviceAsync(userId.Value);
        return Ok(new { advice });
    }

    [HttpGet("goals")]
    public async Task<IActionResult> GetGoalAdvice()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        var advice = await _aiService.GetGoalAdviceAsync(userId.Value);
        return Ok(new { advice });
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        var answer = await _aiService.AskAsync(userId.Value, dto.Question);
        return Ok(new { answer });
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}

public class AskDto
{
    public string Question { get; set; } = string.Empty;
}
