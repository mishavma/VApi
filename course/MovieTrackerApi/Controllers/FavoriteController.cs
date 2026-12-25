using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MovieTrackerApi.Data;
using MovieTrackerApi.DTOs;
using MovieTrackerApi.Models;

namespace MovieTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly AppDbContext _context;

    public FavoritesController(AppDbContext context)
    {
        _context = context;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Получить личный список
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var favorites = await _context.Favorites
            .Where(f => f.UserId == CurrentUserId)
            .Include(f => f.Movie)
            .AsNoTracking()
            .ToListAsync();

        return Ok(favorites);
    }

    // Добавить фильм в личный список
    [HttpPost]
    public async Task<IActionResult> Create(CreateFavoriteRequest request)
    {
        var movie = await _context.Movies.FindAsync(request.MovieId);

        if (movie == null)
        {
            return NotFound(new { message = "Movie not found" });
        }

        var exists = await _context.Favorites.AnyAsync(
            f => f.UserId == CurrentUserId &&
                 f.MovieId == request.MovieId
        );

        if (exists)
        {
            return Conflict(new { message = "Movie already in your list" });
        }

        var favorite = new Favorite
        {
            UserId = CurrentUserId,
            MovieId = request.MovieId,
            Status = "WantToWatch"
        };

        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();

        return Ok(favorite);
    }

    // Изменить запись в личном списке
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateFavoriteRequest request)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(
            f => f.Id == id && f.UserId == CurrentUserId
        );

        if (favorite == null)
        {
            return NotFound(new { message = "Favorite not found" });
        }

        favorite.Status = request.Status;
        favorite.Rating = request.Rating;
        favorite.Notes = request.Notes;

        await _context.SaveChangesAsync();

        return Ok(favorite);
    }

    // Удалить запись из личного списка
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(
            f => f.Id == id && f.UserId == CurrentUserId
        );

        if (favorite == null)
        {
            return NotFound(new { message = "Favorite not found" });
        }

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
