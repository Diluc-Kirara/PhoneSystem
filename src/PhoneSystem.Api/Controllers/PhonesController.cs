using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhoneSystem.Application.Dtos;
using PhoneSystem.Application.Services;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PhonesController : ControllerBase
{
    private readonly IPhoneService _phoneService;

    public PhonesController(IPhoneService phoneService)
    {
        _phoneService = phoneService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PhoneDto>>> GetAll()
    {
        var phones = await _phoneService.GetAllAsync();
        return Ok(phones);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PhoneDto>> GetById(int id)
    {
        try
        {
            var phone = await _phoneService.GetByIdAsync(id);
            return Ok(phone);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PhoneCreateDto dto)
    {
        var phoneId = await _phoneService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = phoneId },
            null
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PhoneUpdateDto dto)
    {
        if (id != dto.PhoneId)
            return BadRequest("ID mismatch.");

        try
        {
            await _phoneService.UpdateAsync(dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _phoneService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}


