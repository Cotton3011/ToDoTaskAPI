using Microsoft.EntityFrameworkCore;
using ToDoTaskAPI.Models;

namespace ToDoTaskAPI.Data;

/// <summary>
/// 開発・Docker 起動時に初期データ（Admin ユーザー）を投入
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IConfiguration configuration)
    {
        await context.Database.MigrateAsync();

        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@example.com";
        var adminPassword = configuration["Seed:AdminPassword"] ?? "Admin1234!";

        if (!await context.Users.AnyAsync(u => u.Email == adminEmail))
        {
            var now = DateTime.UtcNow;
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = adminEmail.ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                Role = AppRoles.Admin,
                CreatedAt = now,
                UpdatedAt = now
            });
            await context.SaveChangesAsync();
        }
    }
}
