using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Interfaces;

public interface IUserRepository
{
    Task<User> GetByIdAsync(long userId);
    Task<User> GetByEmailAsync(string email);
    Task<User> GetByUserNameAsync(string userName);
    Task InsertAsync(User user);
    Task UpdateAsync(User user);
    Task<List<User>> GetAllAsync();
}
