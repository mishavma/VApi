
using System.ComponentModel.DataAnnotations;

public class UpdateFavoriteRequest
{
    [Required]
    [RegularExpression(
        "^(WantToWatch|Watching|Watched|OnHold)$",
        ErrorMessage = "Недопустимый статус просмотра."
    )]
    public string Status { get; set; } = "WantToWatch";

    [Range(1, 10, ErrorMessage = "Оценка должна быть от 1 до 10.")]
    public int? Rating { get; set; }

    [StringLength(1000, ErrorMessage = "Заметка не должна превышать 1000 символов.")]
    public string? Notes { get; set; }
}
