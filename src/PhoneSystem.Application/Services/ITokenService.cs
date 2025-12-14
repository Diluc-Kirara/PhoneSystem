using System.Security.Claims;
using PhoneSystem.Application.Dtos;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Services;

public interface ITokenService
{
    public string GenerateToken(UserTokenDto tokenDto);
}