namespace PhoneSystem.Application.Dtos;

public class PhoneUpdateDto
{
    public int PhoneId { get; set; }
    public string Model { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Color { get; set; } = null!;
    public string CountryMadeIn { get; set; } = null!;
}

