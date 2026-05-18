using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Dtos.Responses;

namespace ToDoTaskAPI.Services.Interfaces;

/// <summary>
/// 認証関連の業務ロジック
/// </summary>
public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
