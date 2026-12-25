using System.ComponentModel.DataAnnotations;
namespace MovieTrackerApi.Models;

public class Movie
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Название обязательно.")]
    [StringLength(150, MinimumLength = 1,
        ErrorMessage = "Название должно содержать от 1 до 150 символов.")]
    public string Title { get; set; }

    public string Description { get; set; } = string.Empty;
    [Range(2000, 2027,
        ErrorMessage = "Указан некорректный год выпуска.")]
    public int ReleaseYear { get; set; }

    public string Type { get; set; } = "Movie";

    [Required(ErrorMessage = "Жанр обязателен.")]
    [StringLength(50,
        ErrorMessage = "Жанр не должен превышать 50 символов.")]
    public string Genre { get; set; } = string.Empty;

    public string? PosterUrl { get; set; }
    
    [Range(1, 100,
        ErrorMessage = "Количество сезонов должно быть от 1 до 100.")]
    public int? Seasons { get; set; }
}