namespace ToDoTaskAPI.Dtos.Requests;

/// <summary>
/// Todo 作成リクエスト
/// </summary>
public class CreateTodoRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
}
