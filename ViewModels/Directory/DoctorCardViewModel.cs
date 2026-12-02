namespace SmartClinic.ViewModels.Directory;

/// <summary>One doctor card on the public list.</summary>
public class DoctorCardViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? ImagePath { get; set; }
    public string? Biography { get; set; }
}
