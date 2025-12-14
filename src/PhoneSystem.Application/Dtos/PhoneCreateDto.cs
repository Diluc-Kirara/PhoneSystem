namespace PhoneSystem.Application.Dtos;

public class PhoneCreateDto
{
    public string Model { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Color { get; set; } = null!;
    public string CountryMadeIn { get; set; } = null!;
    public int UserId { get; set; }
}

