namespace SmartClinic.Dtos;

public class SpecialtyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Number of ACTIVE doctors in this specialty.</summary>
    public int DoctorCount { get; set; }
}
