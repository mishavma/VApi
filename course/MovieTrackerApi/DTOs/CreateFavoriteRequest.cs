
using System.ComponentModel.DataAnnotations;

public class CreateFavoriteRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ID фильма должен быть положительным числом.")]
    public int MovieId { get; set; }
}
