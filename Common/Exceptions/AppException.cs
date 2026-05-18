namespace ToDoTaskAPI.Common.Exceptions;

/// <summary>
/// アプリケーション固有の例外の基底クラス
/// </summary>
public abstract class AppException : Exception
{
    public int StatusCode { get; }

    protected AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}
