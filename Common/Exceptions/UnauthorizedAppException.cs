namespace ToDoTaskAPI.Common.Exceptions;

/// <summary>
/// 認証に失敗した場合（401）
/// </summary>
public class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message) : base(message, StatusCodes.Status401Unauthorized)
    {
    }
}
