using System.Security.Claims;

namespace ToDoTaskAPI.Common;

/// <summary>
/// JWT からログインユーザー ID を取得する拡張メソッド
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("認証情報が無効です。");
        }

        return userId;
    }
}
