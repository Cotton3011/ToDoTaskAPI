using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Models;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Controllers;

/// <summary>
/// 管理者向け Todo API（全ユーザーの Todo を閲覧）
/// </summary>
[ApiController]
[Route("admin/todos")]
[Authorize(Roles = AppRoles.Admin)]
public class AdminTodosController : ControllerBase
{
    private readonly IAdminTodoService _adminTodoService;

    public AdminTodosController(IAdminTodoService adminTodoService)
    {
        _adminTodoService = adminTodoService;
    }

    /// <summary>全 Todo 一覧（Admin のみ）</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetAllTodos(
        [FromQuery] TodoQueryParameters query,
        CancellationToken cancellationToken)
    {
        var result = await _adminTodoService.GetAllTodosAsync(query, cancellationToken);
        return Ok(ApiResponse<object>.Ok(result));
    }
}
