using ToDoTaskAPI.Common;
using ToDoTaskAPI.Dtos.Responses;

namespace ToDoTaskAPI.Services.Interfaces;

/// <summary>
/// 管理者向け Todo 管理の業務ロジック
/// </summary>
public interface IAdminTodoService
{
    Task<PagedResult<AdminTodoResponse>> GetAllTodosAsync(TodoQueryParameters query, CancellationToken cancellationToken = default);
}
