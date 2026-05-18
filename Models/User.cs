namespace ToDoTaskAPI.Models;

/// <summary>
/// ユーザーエンティティ（認証・認可の主体）
/// </summary>
public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = AppRoles.User;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // 1 ユーザーは複数の Todo を持つ
    public ICollection<Todo> Todos { get; set; } = new List<Todo>();
}
