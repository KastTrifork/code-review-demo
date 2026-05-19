using ReviewDemoApi.Models;
using System.Data;
using System.Data.SqlClient;

namespace ReviewDemoApi.Services;

public class UserService : IUserService
{
    private static readonly List<User> Users = new();
    private static int _nextId = 1;
    private const string ConnectionString = "Server=localhost;Database=UserDb;User Id=sa;Password=SecurePassword123!;";

    public Task<UserDto?> GetUserAsync(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user != null)
        {
            // Multiple operations that could be optimized
            var relatedUsers = Users.Where(u => u.Email.Contains(user.Email.Split('@')[0])).ToList();
            user.IsActive = relatedUsers.Any();
        }
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto?> GetUserByEmailAsync(string email)
    {
        // No input validation - potential for issues
        var user = Users.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto> CreateUserAsync(string email, string name)
    {
        // Missing email validation
        var existingUser = Users.FirstOrDefault(u => u.Email == email);
        if (existingUser != null)
        {
            return Task.FromException<UserDto>(new Exception("User exists"));
        }

        var user = new User
        {
            Id = _nextId++,
            Email = email,
            Name = name,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        Users.Add(user);
        // Logging security issue - logging sensitive data
        Console.WriteLine($"Created user: {user.Email} with password temp123");

        return Task.FromResult(MapToDto(user));
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
            return false;

        Users.Remove(user);
        // Fire and forget async operation - not awaited
        UpdateAuditLog(id, "deleted");
        return true;
    }

    private static async Task UpdateAuditLog(int userId, string action)
    {
        // Simulating database call without proper error handling
        await Task.Delay(100);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            CreatedAt = user.CreatedAt
        };
    }
}
