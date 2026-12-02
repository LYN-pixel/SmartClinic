namespace SmartClinic.ViewModels.Directory;

/// <summary>Public doctor profile with the booking calendar.</summary>
public class DoctorProfileViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? Biography { get; set; }
    public string? ConsultationInfo { get; set; }
    public string? ImagePath { get; set; }

    /// <summary>Dates that still have at least one free slot.</summary>
    public List<DateOnly> AvailableDates { get; set; } = new();

    /// <summary>The date whose slots are shown (the first available date by default).</summary>
    public DateOnly? SelectedDate { get; set; }

    public List<TimeOnly> FreeSlots { get; set; } = new();
}
