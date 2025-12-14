using PhoneSystem.Application.Dtos;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public interface IAuthService
{
    Task<long> SignUpUserAsync(RegisterDto userCreateDto);
    Task<LoginResponseDto> LoginUserAsync(LoginDto userLoginDto);
}