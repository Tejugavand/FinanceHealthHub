using FinanceHealthAPI.DTOs.Auth;
using FinanceHealthAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var (ok, msg, data) = await _authService.RegisterAsync(dto);
        if (!ok) return Conflict(new { message = msg });
        return Ok(new { message = msg, data });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var (ok, msg, data) = await _authService.LoginAsync(dto);
        if (!ok) return Unauthorized(new { message = msg });
        return Ok(new { message = msg, data });
    }
}
