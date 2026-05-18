using ToDoTaskAPI.Common;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Dtos.Responses;

namespace ToDoTaskAPI.Services.Interfaces;

/// <summary>
/// Todo 関連の業務ロジック（一般ユーザー向け）
/// </summary>
public interface ITodoService
{
    Task<PagedResult<TodoResponse>> GetMyTodosAsync(Guid userId, TodoQueryParameters query, CancellationToken cancellationToken = default);
    Task<TodoResponse> GetMyTodoByIdAsync(Guid userId, Guid todoId, CancellationToken cancellationToken = default);
    Task<TodoResponse> CreateAsync(Guid userId, CreateTodoRequest request, CancellationToken cancellationToken = default);
    Task<TodoResponse> UpdateAsync(Guid userId, Guid todoId, UpdateTodoRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid todoId, CancellationToken cancellationToken = default);
    Task<TodoResponse> ToggleCompleteAsync(Guid userId, Guid todoId, CancellationToken cancellationToken = default);
}
