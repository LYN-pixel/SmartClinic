namespace SmartClinic.Dtos;

public class DoctorDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? Biography { get; set; }
    public string? ConsultationInfo { get; set; }
    public string? ImagePath { get; set; }
}
