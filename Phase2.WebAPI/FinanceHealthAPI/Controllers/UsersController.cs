using FinanceHealthAPI.Models.Users;
using FinanceHealthAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FinanceHealthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    public UsersController(IUserRepository userRepo) => _userRepo = userRepo;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await _userRepo.GetAllAsync()).Select(ToDto));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return NotFound(new { message = "User not found." });
        return Ok(ToDto(user));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var existing = await _userRepo.GetByEmailAsync(dto.Email);
        if (existing != null) return Conflict(new { message = "Email already registered." });

        var user = new User { FullName = dto.FullName, Email = dto.Email };
        await _userRepo.CreateAsync(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToDto(user));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await _userRepo.DeleteAsync(id)) return NotFound(new { message = "User not found." });
        return NoContent();
    }

    private static object ToDto(User u) => new { u.Id, u.FullName, u.Email, u.CreatedAt };
}

public class CreateUserDto
{
    [Required, MinLength(2)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
}
