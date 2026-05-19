using ReviewDemoApi.Models;

namespace ReviewDemoApi.Services;

public interface IUserService
{
    Task<UserDto?> GetUserAsync(int id);
    Task<UserDto?> GetUserByEmailAsync(string email);
    Task<UserDto> CreateUserAsync(string email, string name, string? phone = null);
    Task<bool> DeleteUserAsync(int id);
    Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request);
}
