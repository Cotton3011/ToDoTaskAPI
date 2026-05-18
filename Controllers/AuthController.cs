using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Controllers;

/// <summary>
/// 認証 API（登録・ログイン・自分の情報取得）
/// </summary>
[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>ユーザー登録</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _authService.RegisterAsync(request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(user, "ユーザー登録が完了しました。"));
    }

    /// <summary>ログイン（JWT 発行）</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var auth = await _authService.LoginAsync(request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(auth, "ログインに成功しました。"));
    }

    /// <summary>ログインユーザー情報取得</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Me(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var user = await _authService.GetCurrentUserAsync(userId, cancellationToken);
        return Ok(ApiResponse<object>.Ok(user));
    }
}
