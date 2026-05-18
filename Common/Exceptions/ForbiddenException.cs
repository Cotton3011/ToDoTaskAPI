namespace ToDoTaskAPI.Common.Exceptions;

/// <summary>
/// 権限がない場合（403）
/// </summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message) : base(message, StatusCodes.Status403Forbidden)
    {
    }
}
