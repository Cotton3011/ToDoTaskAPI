using ToDoTaskAPI.Models;

namespace ToDoTaskAPI.Services.Interfaces;

/// <summary>
/// JWT トークン生成のインターフェース
/// </summary>
public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
