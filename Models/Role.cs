namespace ToDoTaskAPI.Models;

/// <summary>
/// ユーザーのロール定義（JWT の Role クレームと DB の Role 列に使用）
/// </summary>
public static class AppRoles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
