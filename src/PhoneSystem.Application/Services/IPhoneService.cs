using PhoneSystem.Application.Dtos;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public interface IPhoneService
{
    Task<IEnumerable<PhoneDto>> GetAllAsync();
    Task<PhoneDto> GetByIdAsync(int id);
    Task<int> CreateAsync(PhoneCreateDto dto);
    Task UpdateAsync(PhoneUpdateDto dto);
    Task DeleteAsync(int id);
}
