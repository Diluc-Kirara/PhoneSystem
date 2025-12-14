using PhoneSystem.Application.Dtos;
using PhoneSystem.Application.Interfaces;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<bool> UserExistsAsync(long userId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        return user != null;
    }

    public async Task<string> GetEmailAsync(long userId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) throw new KeyNotFoundException("User not found");
        return user.Email;
    }

    public async Task SetRoleAsync(long userId, UserRole role)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) throw new KeyNotFoundException("User not found");

        user.Role = role;
        await _userRepo.UpdateAsync(user);
    }

    public async Task<List<UserTokenDto>> GetAllUsersAsync()
    {
        var users = await _userRepo.GetAllAsync();
        return users.Select(u => new UserTokenDto
        {
            UserId = u.UserId,
            UserName = u.UserName,
            Email = u.Email,
            Role = u.Role
        }).ToList();
    }
}
