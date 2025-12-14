using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Application.Dtos;

public class UserTokenDto
{
    public long UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public UserRole Role { get; set; }
}
