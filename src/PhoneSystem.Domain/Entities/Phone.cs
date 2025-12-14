namespace PhoneSystem.Domain.Entities;

public class Phone
{
    public int PhoneId { get; set; }
    public string Model { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }
    public string CountryMadeIn { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }
}
