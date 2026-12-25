
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValeraApi.DTOs;
using ValeraApi.Services;

namespace ValeraApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.Username))
        {
            return BadRequest(new
            {
                message = "Email, пароль и имя пользователя обязательны."
            });
        }

        if (request.Password.Length < 8)
        {
            return BadRequest(new
            {
                message = "Пароль должен содержать минимум 8 символов."
            });
        }

        try
        {
            var (user, error) = await _authService.RegisterAsync(request);

            if (error != null)
                return Conflict(new { message = error });

            return Ok(new
            {
                message = "Регистрация прошла успешно.",
                userId = user!.Id,
                email = user.Email,
                username = user.Username,
                role = user.Role
            });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Пользователь с таким email уже существует."
            });
        }
    }

    [HttpPut("users/{id:int}/role")]
    [Authorize (Roles="Admin")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] ChangeRoleRequest request)
    {
        var changed = await _authService.ChangeRoleAsync(id, request.Role);
        if (!changed)
            return NotFound("не найден");
        return Ok("Изменено");
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                message = "Email и пароль обязательны."
            });
        }

        var response = await _authService.LoginAsync(request);

        if (response == null)
        {
            return Unauthorized(new
            {
                message = "Неверный email или пароль."
            });
        }

        return Ok(response);
    }
}
