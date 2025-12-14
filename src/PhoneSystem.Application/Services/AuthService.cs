using PhoneSystem.Application.Dtos;
using PhoneSystem.Application.Interfaces;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public class AuthService : IAuthService
{
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;

    public AuthService(ITokenService tokenService, IUserRepository userRepository)
    {
        _tokenService = tokenService;
        _userRepository = userRepository;
    }

    public async Task<LoginResponseDto> LoginUserAsync(LoginDto userLoginDto)
    {
        var user = await _userRepository.GetByEmailAsync(userLoginDto.EmailOrUserName)
                   ?? await _userRepository.GetByUserNameAsync(userLoginDto.EmailOrUserName);

        if (user == null)
            throw new Exception("UserName or password incorrect");

        if (!PasswordHasher.Verify(userLoginDto.Password, user.Password, user.Salt))
            throw new Exception("UserName or password incorrect");

        var userTokenDto = new UserTokenDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            Email = user.Email,
            Role = user.Role
        };

        var token = _tokenService.GenerateToken(userTokenDto);

        return new LoginResponseDto
        {
            AccessToken = token
        };
    }

    public async Task<long> SignUpUserAsync(RegisterDto userCreateDto)
    {
        var tupleFromHasher = PasswordHasher.Hasher(userCreateDto.Password);

        var user = new User
        {
            UserName = userCreateDto.UserName,
            Email = userCreateDto.Email,
            Password = tupleFromHasher.Hash,
            Salt = tupleFromHasher.Salt,
            Role = UserRole.User
        };

        await _userRepository.InsertAsync(user);

        return user.UserId;
    }

}


