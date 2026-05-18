namespace ToDoTaskAPI.Dtos.Responses;

/// <summary>
/// 管理者向け Todo レスポンス（所有者のメールも含む）
/// </summary>
public class AdminTodoResponse : TodoResponse
{
    public string OwnerEmail { get; set; } = string.Empty;
}
