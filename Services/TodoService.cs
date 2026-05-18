using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Common.Exceptions;
using ToDoTaskAPI.Data;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Dtos.Responses;
using ToDoTaskAPI.Models;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Services;

/// <summary>
/// Todo の CRUD と完了切り替え（自分の Todo のみ操作可能）
/// </summary>
public class TodoService : ITodoService
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public TodoService(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<PagedResult<TodoResponse>> GetMyTodosAsync(
        Guid userId,
        TodoQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        var todosQuery = _dbContext.Todos
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        todosQuery = TodoQueryHelper.ApplyFilters(todosQuery, query);
        todosQuery = TodoQueryHelper.ApplySorting(todosQuery, query);

        return await TodoQueryHelper.ToPagedResultAsync(
            todosQuery,
            query.PageNumber,
            query.PageSize,
            items => _mapper.Map<IEnumerable<TodoResponse>>(items),
            cancellationToken);
    }

    public async Task<TodoResponse> GetMyTodoByIdAsync(
        Guid userId,
        Guid todoId,
        CancellationToken cancellationToken = default)
    {
        var todo = await _dbContext.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == todoId, cancellationToken);

        if (todo == null)
        {
            throw new NotFoundException("Todo が見つかりません。");
        }

        // 他人の Todo は参照不可
        if (todo.UserId != userId)
        {
            throw new ForbiddenException("この Todo にアクセスする権限がありません。");
        }

        return _mapper.Map<TodoResponse>(todo);
    }

    public async Task<TodoResponse> CreateAsync(
        Guid userId,
        CreateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var todo = new Todo
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            IsCompleted = false,
            DueDate = request.DueDate,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Todos.Add(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TodoResponse>(todo);
    }

    public async Task<TodoResponse> UpdateAsync(
        Guid userId,
        Guid todoId,
        UpdateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        var todo = await _dbContext.Todos
            .FirstOrDefaultAsync(t => t.Id == todoId, cancellationToken);

        if (todo == null)
        {
            throw new NotFoundException("Todo が見つかりません。");
        }

        if (todo.UserId != userId)
        {
            throw new ForbiddenException("この Todo を更新する権限がありません。");
        }

        todo.Title = request.Title.Trim();
        todo.Description = request.Description?.Trim();
        todo.IsCompleted = request.IsCompleted;
        todo.DueDate = request.DueDate;
        todo.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TodoResponse>(todo);
    }

    public async Task DeleteAsync(Guid userId, Guid todoId, CancellationToken cancellationToken = default)
    {
        var todo = await _dbContext.Todos
            .FirstOrDefaultAsync(t => t.Id == todoId, cancellationToken);

        if (todo == null)
        {
            throw new NotFoundException("Todo が見つかりません。");
        }

        if (todo.UserId != userId)
        {
            throw new ForbiddenException("この Todo を削除する権限がありません。");
        }

        _dbContext.Todos.Remove(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TodoResponse> ToggleCompleteAsync(
        Guid userId,
        Guid todoId,
        CancellationToken cancellationToken = default)
    {
        var todo = await _dbContext.Todos
            .FirstOrDefaultAsync(t => t.Id == todoId, cancellationToken);

        if (todo == null)
        {
            throw new NotFoundException("Todo が見つかりません。");
        }

        if (todo.UserId != userId)
        {
            throw new ForbiddenException("この Todo を更新する権限がありません。");
        }

        todo.IsCompleted = !todo.IsCompleted;
        todo.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TodoResponse>(todo);
    }
}
