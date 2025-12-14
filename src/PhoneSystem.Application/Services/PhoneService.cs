using PhoneSystem.Application.Dtos;
using PhoneSystem.Application.Interfaces;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public class PhoneService : IPhoneService
{
    private readonly IPhoneRepository _repo;

    public PhoneService(IPhoneRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<PhoneDto>> GetAllAsync()
    {
        var phones = await _repo.GetAllAsync();

        return phones.Select(p => new PhoneDto
        {
            PhoneId = p.PhoneId,
            Model = p.Model,
            Name = p.Name,
            Color = p.Color,
            CountryMadeIn = p.CountryMadeIn,
            UserId = p.UserId
        });
    }

    public async Task<PhoneDto> GetByIdAsync(int id)
    {
        var phone = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Phone not found");

        return new PhoneDto
        {
            PhoneId = phone.PhoneId,
            Model = phone.Model,
            Name = phone.Name,
            Color = phone.Color,
            CountryMadeIn = phone.CountryMadeIn,
            UserId = phone.UserId
        };
    }

    public async Task<int> CreateAsync(PhoneCreateDto dto)
    {
        var phone = new Phone
        {
            Model = dto.Model,
            Name = dto.Name,
            Color = dto.Color,
            CountryMadeIn = dto.CountryMadeIn,
            UserId = dto.UserId
        };

        await _repo.AddAsync(phone);
        return phone.PhoneId;
    }

    public async Task UpdateAsync(PhoneUpdateDto dto)
    {
        var phone = await _repo.GetByIdAsync(dto.PhoneId)
            ?? throw new KeyNotFoundException("Phone not found");

        phone.Model = dto.Model;
        phone.Name = dto.Name;
        phone.Color = dto.Color;
        phone.CountryMadeIn = dto.CountryMadeIn;

        await _repo.UpdateAsync(phone);
    }

    public async Task DeleteAsync(int id)
    {
        var exists = await _repo.GetByIdAsync(id);
        if (exists == null)
            throw new KeyNotFoundException("Phone not found");

        await _repo.DeleteAsync(id);
    }
}

