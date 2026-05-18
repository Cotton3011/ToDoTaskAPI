using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Controllers;

/// <summary>
/// Todo API（認証済みユーザーの自分の Todo のみ操作）
/// </summary>
[ApiController]
[Route("todos")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    /// <summary>Todo 一覧（検索・フィルター・ソート・ページネーション）</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetTodos(
        [FromQuery] TodoQueryParameters query,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _todoService.GetMyTodosAsync(userId, query, cancellationToken);
        return Ok(ApiResponse<object>.Ok(result));
    }

    /// <summary>Todo 詳細</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> GetTodo(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var todo = await _todoService.GetMyTodoByIdAsync(userId, id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(todo));
    }

    /// <summary>Todo 作成</summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateTodo(
        [FromBody] CreateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var todo = await _todoService.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, ApiResponse<object>.Ok(todo, "Todo を作成しました。"));
    }

    /// <summary>Todo 更新</summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateTodo(
        Guid id,
        [FromBody] UpdateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var todo = await _todoService.UpdateAsync(userId, id, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(todo, "Todo を更新しました。"));
    }

    /// <summary>Todo 削除</summary>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteTodo(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        await _todoService.DeleteAsync(userId, id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Todo を削除しました。"));
    }

    /// <summary>完了 / 未完了の切り替え</summary>
    [HttpPatch("{id:guid}/complete")]
    public async Task<ActionResult<ApiResponse<object>>> ToggleComplete(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var todo = await _todoService.ToggleCompleteAsync(userId, id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(todo, "完了状態を切り替えました。"));
    }
}
