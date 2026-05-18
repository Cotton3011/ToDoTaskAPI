namespace ToDoTaskAPI.Common.Exceptions;

/// <summary>
/// リソースが見つからない場合（404）
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, StatusCodes.Status404NotFound)
    {
    }
}
