using Microsoft.EntityFrameworkCore;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Common.Exceptions;
using ToDoTaskAPI.Data;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Mappings;
using ToDoTaskAPI.Models;
using ToDoTaskAPI.Services;

namespace ToDoTaskAPI.Tests;

/// <summary>
/// TodoService の基本テスト（自分の Todo のみ操作可能）
/// </summary>
public class TodoServiceTests
{
    private static (AppDbContext Context, Guid OwnerId, Guid OtherUserId, Guid TodoId) CreateSeedData()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var todoId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        context.Users.AddRange(
            new User { Id = ownerId, Email = "owner@test.com", PasswordHash = "hash", Role = AppRoles.User, CreatedAt = now, UpdatedAt = now },
            new User { Id = otherUserId, Email = "other@test.com", PasswordHash = "hash", Role = AppRoles.User, CreatedAt = now, UpdatedAt = now });

        context.Todos.Add(new Todo
        {
            Id = todoId,
            UserId = ownerId,
            Title = "テスト Todo",
            IsCompleted = false,
            CreatedAt = now,
            UpdatedAt = now
        });

        context.SaveChanges();
        return (context, ownerId, otherUserId, todoId);
    }

    private static TodoService CreateTodoService(AppDbContext context)
    {
        var mapper = new AutoMapper.MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();
        return new TodoService(context, mapper);
    }

    [Fact]
    public async Task GetMyTodoByIdAsync_本人_取得成功()
    {
        var (context, ownerId, _, todoId) = CreateSeedData();
        await using (context)
        {
            var service = CreateTodoService(context);
            var result = await service.GetMyTodoByIdAsync(ownerId, todoId);
            Assert.Equal("テスト Todo", result.Title);
        }
    }

    [Fact]
    public async Task GetMyTodoByIdAsync_他人_ForbiddenException()
    {
        var (context, _, otherUserId, todoId) = CreateSeedData();
        await using (context)
        {
            var service = CreateTodoService(context);
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.GetMyTodoByIdAsync(otherUserId, todoId));
        }
    }

    [Fact]
    public async Task CreateAsync_正常系_Todoが作成される()
    {
        var (context, ownerId, _, _) = CreateSeedData();
        await using (context)
        {
            var service = CreateTodoService(context);
            var result = await service.CreateAsync(ownerId, new CreateTodoRequest
            {
                Title = "新規 Todo",
                Description = "説明"
            });

            Assert.Equal("新規 Todo", result.Title);
            Assert.Equal(ownerId, result.UserId);
        }
    }

    [Fact]
    public async Task ToggleCompleteAsync_完了状態が切り替わる()
    {
        var (context, ownerId, _, todoId) = CreateSeedData();
        await using (context)
        {
            var service = CreateTodoService(context);
            var result = await service.ToggleCompleteAsync(ownerId, todoId);
            Assert.True(result.IsCompleted);
        }
    }

    [Fact]
    public async Task GetMyTodosAsync_検索とページネーション()
    {
        var (context, ownerId, _, _) = CreateSeedData();
        await using (context)
        {
            var service = CreateTodoService(context);
            var result = await service.GetMyTodosAsync(ownerId, new TodoQueryParameters
            {
                Search = "テスト",
                PageNumber = 1,
                PageSize = 10
            });

            Assert.Single(result.Items);
        }
    }
}
