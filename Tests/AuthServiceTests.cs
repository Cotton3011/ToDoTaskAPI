using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ToDoTaskAPI.Common;
using ToDoTaskAPI.Common.Exceptions;
using ToDoTaskAPI.Data;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Mappings;
using ToDoTaskAPI.Services;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Tests;

/// <summary>
/// AuthService の基本テスト
/// </summary>
public class AuthServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static AuthService CreateAuthService(AppDbContext context)
    {
        var jwtSettings = Options.Create(new JwtSettings
        {
            Key = "ToDoTaskAPI-Super-Secret-Key-At-Least-32-Chars!",
            Issuer = "Test",
            Audience = "Test",
            ExpireMinutes = 60
        });

        var jwtService = new JwtTokenService(jwtSettings);
        var mapper = new AutoMapper.MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();
        return new AuthService(context, jwtService, mapper);
    }

    [Fact]
    public async Task RegisterAsync_正常系_ユーザーが作成される()
    {
        await using var context = CreateDbContext();
        var service = CreateAuthService(context);

        var result = await service.RegisterAsync(new RegisterRequest
        {
            Email = "user@example.com",
            Password = "Password123"
        });

        Assert.Equal("user@example.com", result.Email);
        Assert.Equal("User", result.Role);
    }

    [Fact]
    public async Task RegisterAsync_重複メール_ConflictException()
    {
        await using var context = CreateDbContext();
        var service = CreateAuthService(context);

        var request = new RegisterRequest
        {
            Email = "dup@example.com",
            Password = "Password123"
        };

        await service.RegisterAsync(request);

        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(request));
    }

    [Fact]
    public async Task LoginAsync_正常系_トークンが返る()
    {
        await using var context = CreateDbContext();
        var service = CreateAuthService(context);

        await service.RegisterAsync(new RegisterRequest
        {
            Email = "login@example.com",
            Password = "Password123"
        });

        var auth = await service.LoginAsync(new LoginRequest
        {
            Email = "login@example.com",
            Password = "Password123"
        });

        Assert.False(string.IsNullOrWhiteSpace(auth.Token));
        Assert.Equal("login@example.com", auth.User.Email);
    }

    [Fact]
    public async Task LoginAsync_パスワード不一致_UnauthorizedAppException()
    {
        await using var context = CreateDbContext();
        var service = CreateAuthService(context);

        await service.RegisterAsync(new RegisterRequest
        {
            Email = "wrong@example.com",
            Password = "Password123"
        });

        await Assert.ThrowsAsync<UnauthorizedAppException>(() => service.LoginAsync(new LoginRequest
        {
            Email = "wrong@example.com",
            Password = "WrongPassword"
        }));
    }
}
