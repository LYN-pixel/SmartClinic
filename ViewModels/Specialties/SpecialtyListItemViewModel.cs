namespace SmartClinic.ViewModels.Specialties;

/// <summary>One row of the specialties table (also used by the Details page).</summary>
public class SpecialtyListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconOrImagePath { get; set; }
    public bool IsActive { get; set; }

    public int DoctorCount { get; set; }
}
