using ReviewDemoApi.Models;

namespace ReviewDemoApi.Services;

public interface IUserService
{
    Task<UserDto?> GetUserAsync(int id);
    Task<UserDto?> GetUserByEmailAsync(string email);
    Task<UserDto> CreateUserAsync(string email, string name);
    Task<bool> DeleteUserAsync(int id);
}
