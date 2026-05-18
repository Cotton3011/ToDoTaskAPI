namespace ToDoTaskAPI.Common.Exceptions;

/// <summary>
/// 重複登録など競合が発生した場合（409）
/// </summary>
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, StatusCodes.Status409Conflict)
    {
    }
}
