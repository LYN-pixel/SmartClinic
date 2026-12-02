namespace SmartClinic.Dtos;

/// <summary>One doctor in the public list. Email and phone are NOT exposed.</summary>
public class DoctorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? ImagePath { get; set; }
}
