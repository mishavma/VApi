namespace ValeraApi.Models;

public class AppUser
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    // Здесь хранится хэш, а не исходный пароль
    public string PasswordHash { get; set; } = string.Empty;

    // Новые пользователи по умолчанию получают роль User
    public string Role { get; set; } = "User";

    public List<Valera> Valeras { get; set; } = new();
}
