using PhoneSystem.Application.Dtos;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public interface IUserService
{
    Task<bool> UserExistsAsync(long userId);
    Task<string> GetEmailAsync(long userId);
    Task SetRoleAsync(long userId, UserRole role);
    Task<List<UserTokenDto>> GetAllUsersAsync();
}