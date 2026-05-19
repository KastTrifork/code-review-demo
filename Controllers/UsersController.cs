using Microsoft.AspNetCore.Mvc;
using ReviewDemoApi.Models;
using ReviewDemoApi.Services;

namespace ReviewDemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private string? _adminToken;

    public UsersController(IUserService userService)
    {
        _userService = userService;
        // Hardcoded token - security issue
        _adminToken = "admin_token_12345";
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        try
        {
            var user = await _userService.GetUserAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }
        catch
        {
            // Swallowing exceptions without logging
            return StatusCode(500);
        }
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserRequest request)
    {
        // Missing model validation
        var user = await _userService.CreateUserAsync(request.Email, request.Name);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserDto>> GetUserByEmail(string email)
    {
        // Potential injection issue - email not validated
        var user = await _userService.GetUserByEmailAsync(email);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        // No authorization check - anyone can delete users
        var result = await ((dynamic)_userService).DeleteUserAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpGet("list")]
    public ActionResult<List<UserDto>> GetAllUsers()
    {
        // N+1 query problem when iterating
        var users = new List<UserDto>();
        for (int i = 1; i <= 100; i++)
        {
            var user = _userService.GetUserAsync(i);
            if (user.Result != null)
                users.Add(user.Result);
        }
        return Ok(users);
    }
}
