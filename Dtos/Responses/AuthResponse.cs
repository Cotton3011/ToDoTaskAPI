namespace ToDoTaskAPI.Dtos.Responses;

/// <summary>
/// ログイン成功時のレスポンス（JWT トークンを返す）
/// </summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponse User { get; set; } = null!;
}
