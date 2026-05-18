using System.Net;
using System.Text.Json;
using FluentValidation;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Common.Exceptions;

namespace ToDoTaskAPI.Middleware;

/// <summary>
/// 未処理例外をキャッチし、統一された JSON レスポンスを返す Middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = MapException(exception);

        if (statusCode >= (int)HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "未処理の例外が発生しました。");
        }
        else
        {
            _logger.LogWarning(exception, "業務例外: {Message}", message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = ApiResponse<object>.Fail(message, errors);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private static (int StatusCode, string Message, IEnumerable<string>? Errors) MapException(Exception exception)
    {
        return exception switch
        {
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "入力内容に誤りがあります。",
                validationEx.Errors.Select(e => e.ErrorMessage)),

            AppException appEx => (
                appEx.StatusCode,
                appEx.Message,
                null),

            _ => (
                StatusCodes.Status500InternalServerError,
                "サーバー内部でエラーが発生しました。",
                null)
        };
    }
}
