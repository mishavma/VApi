using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieTrackerApi.Data;
using MovieTrackerApi.Models;

namespace MovieTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;
    public MoviesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/movies
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var movies = await _context.Movies
            .AsNoTracking()
            .ToListAsync();

        return Ok(movies);
    }

     // GET: api/movies/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await _context.Movies
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound(new { message = "Movie not found" });
        }

        return Ok(movie);
    }

    // POST: api/movies
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Movie movie)
    {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = movie.Id },
            movie
        );
    }

    // PUT: api/movies/1
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, Movie updatedMovie)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
        {
            return NotFound(new { message = "Movie not found" });
        }

        movie.Title = updatedMovie.Title;
        movie.Description = updatedMovie.Description;
        movie.ReleaseYear = updatedMovie.ReleaseYear;
        movie.Type = updatedMovie.Type;
        movie.Genre = updatedMovie.Genre;
        movie.PosterUrl = updatedMovie.PosterUrl;
        movie.Seasons = updatedMovie.Seasons;

        await _context.SaveChangesAsync();

        return Ok(movie);
    }

    // DELETE: api/movies/1
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
        {
            return NotFound(new { message = "Movie not found" });
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}