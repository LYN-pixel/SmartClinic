namespace SmartClinic.ViewModels.Doctors;

/// <summary>One row of the doctors table.</summary>
public class DoctorListItemViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }
}
