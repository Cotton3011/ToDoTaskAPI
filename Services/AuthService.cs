using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoTaskAPI.Common.Exceptions;
using ToDoTaskAPI.Data;
using ToDoTaskAPI.Dtos.Requests;
using ToDoTaskAPI.Dtos.Responses;
using ToDoTaskAPI.Models;
using ToDoTaskAPI.Services.Interfaces;

namespace ToDoTaskAPI.Services;

/// <summary>
/// 認証・ユーザー登録の業務ロジック
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IMapper _mapper;

    public AuthService(AppDbContext dbContext, IJwtTokenService jwtTokenService, IMapper mapper)
    {
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _mapper = mapper;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        // 同じメールアドレスが既に登録されていないか確認
        var emailExists = await _dbContext.Users
            .AnyAsync(u => u.Email == request.Email, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("このメールアドレスは既に登録されています。");
        }

        var now = DateTime.UtcNow;
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email.Trim().ToLowerInvariant(),
            // 平文パスワードは保存せず、BCrypt でハッシュ化
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = AppRoles.User,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAppException("メールアドレスまたはパスワードが正しくありません。");
        }

        var (token, expiresAt) = _jwtTokenService.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = _mapper.Map<UserResponse>(user)
        };
    }

    public async Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("ユーザーが見つかりません。");
        }

        return _mapper.Map<UserResponse>(user);
    }
}
