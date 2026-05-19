using ReviewDemoApi.Models;

namespace ReviewDemoApi.Services;

public class UserService : IUserService
{
    private static readonly List<User> Users = new();
    private static int _nextId = 1;

    public Task<UserDto?> GetUserAsync(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto?> GetUserByEmailAsync(string email)
    {
        var user = Users.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto> CreateUserAsync(string email, string name)
    {
        var user = new User
        {
            Id = _nextId++,
            Email = email,
            Name = name,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        Users.Add(user);
        return Task.FromResult(MapToDto(user));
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
