using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Interfaces;

public interface IPhoneRepository
{
    Task<Phone> GetByIdAsync(int id);
    Task<IEnumerable<Phone>> GetAllAsync();
    Task AddAsync(Phone entity);
    Task UpdateAsync(Phone entity);
    Task DeleteAsync(int id);
}
