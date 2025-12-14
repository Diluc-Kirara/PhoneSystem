using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhoneSystem.Application.Dtos;
using PhoneSystem.Application.Services;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserTokenDto>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("{id:long}/email")]
    public async Task<ActionResult<string>> GetUserEmail(long id)
    {
        try
        {
            var email = await _userService.GetEmailAsync(id);
            return Ok(email);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("User not found");
        }
    }

    [HttpGet("{id:long}/exists")]
    public async Task<ActionResult<bool>> UserExists(long id)
    {
        var exists = await _userService.UserExistsAsync(id);
        return Ok(exists);
    }

    [HttpPut("{id:long}/role")]
    public async Task<IActionResult> SetUserRole(long id, [FromBody] UserRole role)
    {
        try
        {
            await _userService.SetRoleAsync(id, role);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound("User not found");
        }
    }
}

