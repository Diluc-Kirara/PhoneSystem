using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhoneSystem.Application.Dtos;
using PhoneSystem.Application.Services;

namespace PhoneSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto dto)
    {
        try
        {
            var result = await _authService.LoginUserAsync(dto);
            return Ok(result);
        }
        catch (Exception)
        {
            return Unauthorized("Invalid credentials");
        }
    }

    [HttpPost("register")]
    public async Task<ActionResult<long>> Register([FromBody] RegisterDto dto)
    {
        try
        {
            var userId = await _authService.SignUpUserAsync(dto);
            return CreatedAtAction(nameof(Register), new { id = userId }, userId);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

