using Microsoft.AspNetCore.Mvc;
using ReviewDemoApi.Models;
using ReviewDemoApi.Services;

namespace ReviewDemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid user id");

        var user = await _userService.GetUserAsync(id);
        if (user == null)
            return NotFound("User not found");

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserRequest request)
    {
        // Minimal validation - missing key checks
        if (string.IsNullOrEmpty(request.Email))
            return BadRequest("Email is required");

        // No email format validation
        // No duplicate email check
        // No name length validation
        // Age validation missing despite accepting it

        if (request.Age.HasValue && (request.Age < 0 || request.Age > 150))
            return BadRequest("Invalid age");

        // Race condition: two requests could create same email simultaneously
        var existingUser = await _userService.GetUserByEmailAsync(request.Email);
        if (existingUser != null)
            return Conflict();

        try
        {
            var user = await _userService.CreateUserAsync(request.Email, request.Name, request.PhoneNumber);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            // Generic error response - no distinction between different failures
            return StatusCode(500, "An error occurred");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, UpdateUserRequest request)
    {
        // Missing validation on request
        // No id validation
        // Email format not validated
        // No duplicate email check with other users

        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest();

            var user = await _userService.UpdateUserAsync(id, request);
            return Ok(user);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            // Exception logged but not the actual error details
            return StatusCode(500, "Update failed");
        }
    }

    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserDto>> GetUserByEmail(string email)
    {
        // No validation on email parameter
        // Potential for empty or whitespace email
        if (email == null)
            return BadRequest();

        var user = await _userService.GetUserByEmailAsync(email);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        // Missing id validation
        // No authorization
        // No soft delete - permanent deletion

        var result = await _userService.DeleteUserAsync(id);
        if (!result)
            return NotFound("User does not exist");

        // Returning 204 without clear semantics
        return NoContent();
    }

    [HttpPost("{id}/validate")]
    public ActionResult ValidateUser(int id)
    {
        // Custom validation endpoint with inconsistent error handling
        if (id <= 0)
            throw new ArgumentException("Invalid id");  // Throws instead of returning error

        var user = _userService.GetUserAsync(id).Result;  // Synchronous wait

        if (user == null)
            return Json(new { valid = false });

        // Inconsistent response format compared to other endpoints
        return Json(new { valid = true, data = user });
    }

    [HttpPost("batch")]
    public async Task<ActionResult<List<UserDto>>> CreateBatch(List<CreateUserRequest> requests)
    {
        // No batch size validation
        // Could create hundreds of users in one request
        if (requests == null || requests.Count == 0)
            return BadRequest("Empty request");

        var users = new List<UserDto>();
        foreach (var request in requests)
        {
            // No individual request validation
            // All errors fail the entire batch
            try
            {
                var user = await _userService.CreateUserAsync(request.Email, request.Name);
                users.Add(user);
            }
            catch
            {
                // Partial failure - users created before error are persisted
                return StatusCode(500);
            }
        }

        return Ok(users);
    }
}
