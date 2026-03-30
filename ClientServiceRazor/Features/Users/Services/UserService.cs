using System.Text;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using ClientServiceRazor.Features.Data;
using ClientServiceRazor.Features.Users.Models;

namespace ClientServiceRazor.Features.Users.Services;

public class UserService
{
    private readonly ApplicationDbContext _dbContext;
    public UserService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> AuthenticateAsync(string login, string password)
    {
        var hash = PasswordHelper.__helperComputeHash(password);
        return await _dbContext.Users
            .Include(u => u.Role)
            .Include(u => u.Status)
            .FirstOrDefaultAsync(u => u.Login == login && u.Password == hash);
    }

    public async Task<User?> RegisterAsync(string login, string password, string email)
    {
        // Ensure there is at least one Role and Status in DB
        var role = await _dbContext.Roles.FirstOrDefaultAsync();
        if (role == null)
        {
            role = new Role { Id = Guid.NewGuid(), Name = "User" };
            _dbContext.Roles.Add(role);
        }

        var status = await _dbContext.Statuses.FirstOrDefaultAsync();
        if (status == null)
        {
            status = new Status { Id = Guid.NewGuid(), Name = "Active" };
            _dbContext.Statuses.Add(status);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Login = login,
            Password = PasswordHelper.__helperComputeHash(password),
            RoleId = role.Id,
            StatusId = status.Id,
            Email = email,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetUserByIdAsync(Guid userId)
    {
        return await _dbContext.Users
            .Include(u => u.Role)
            .Include(u => u.Status)
            .FirstOrDefaultAsync(x => x.Id == userId);
    }

    public async Task<IList<User>> GetAllUsersAsync()
    {
        return await _dbContext.Users
            .Include(u => u.Role)
            .Include(u => u.Status)
            .ToListAsync();
    }
}

public static class PasswordHelper
{
    public static string __helperComputeHash(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha256.ComputeHash(bytes);
        var builder = new StringBuilder();
        foreach (var b in hashBytes)
        {
            builder.Append(b.ToString("x2"));
        }
        return builder.ToString();
    }
}
