namespace PhoneSystem.Domain.Entities;

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public string Password { get; set; }
    public string Salt { get; set; }

    public ICollection<Phone> Phones { get; set; }
}

