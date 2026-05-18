using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Data;
using ToDoTaskAPI.Dtos.Responses;
using ToDoTaskAPI.Models;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Services;

/// <summary>
/// 管理者向け：全ユーザーの Todo を一覧取得
/// </summary>
public class AdminTodoService : IAdminTodoService
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public AdminTodoService(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<PagedResult<AdminTodoResponse>> GetAllTodosAsync(
        TodoQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Todo> todosQuery = _dbContext.Todos
            .AsNoTracking()
            .Include(t => t.User);

        todosQuery = TodoQueryHelper.ApplyFilters(todosQuery, query);
        todosQuery = TodoQueryHelper.ApplySorting(todosQuery, query);

        return await TodoQueryHelper.ToPagedResultAsync(
            todosQuery,
            query.PageNumber,
            query.PageSize,
            items => _mapper.Map<IEnumerable<AdminTodoResponse>>(items),
            cancellationToken);
    }
}
