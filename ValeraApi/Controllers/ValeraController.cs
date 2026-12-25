
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ValeraApi.Models;
using ValeraApi.Services;
using ValeraApi.DTOs;

namespace ValeraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ValeraController : ControllerBase
{
    private readonly ValeraService _service;

    public ValeraController(ValeraService service)
    {
        _service = service;
    }

    // Получаем ID текущего пользователя из JWT.
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue("UserId")!);

    // Проверяем, является ли пользователь администратором.
    private bool IsAdmin => User.IsInRole("Admin");

    // GET: api/valera
    // Доступно только Admin.
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<Valera>>> GetAll(
        [FromQuery] string? search)
    {
        return Ok(await _service.GetAllAsync(search));
    }

    // GET: api/valera/my
    // Получить только собственных Валер.
    [HttpGet("my")]
    public async Task<ActionResult<List<Valera>>> GetMy(
        [FromQuery] string? search)
    {
        return Ok(await _service.GetMyAsync(CurrentUserId, search));
    }

    // GET: api/valera/1
    // User получает только свою Валеру, Admin — любую.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Valera>> GetValera(int id)
    {
        var valera = await _service.GetValeraAsync(
            id, CurrentUserId, IsAdmin);

        if (valera == null)
            return NotFound();

        return Ok(valera);
    }

    // POST: api/valera
    // Создать Валеру для текущего пользователя.
    [HttpPost]
    public async Task<ActionResult<Valera>> CreateValera(
        CreateValeraRequest request)
    {
        var valera = new Valera
        {
            Name = request.Name
        };

        valera.Reset(
            request.Health,
            request.Alcohol,
            request.Joy,
            request.Fatigue,
            request.Money
        );

        var created = await _service.CreateValeraAsync(
            valera, CurrentUserId);

        return CreatedAtAction(
            nameof(GetValera),
            new { id = created.Id },
            created
        );
    }

    // POST: api/valera/1/action/work
    // User может выполнять действия только со своей Валерой.
    [HttpPost("{id:int}/action/{actionName}")]
    public async Task<ActionResult<Valera>> PerformAction(
        int id,
        string actionName)
    {
        try
        {
            var result = await _service.PerformActionAsync(
                id, actionName, CurrentUserId, IsAdmin);

            if (result == null)
                return NotFound("Валера не найдена.");

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE: api/valera/1
    // Удалять Валер может только Admin.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteValera(int id)
    {
        var deleted = await _service.DeleteValeraAsync(id);

        if (!deleted)
            return NotFound("Валера не найдена.");

        return NoContent();
    }
}
