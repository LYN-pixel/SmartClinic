using SmartClinic.Models.Enums;
using SmartClinic.ViewModels.Appointments;

namespace SmartClinic.ViewModels.Admin;

public class PatientDetailsViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public DateTime RegisteredAt { get; set; }
    public bool IsActive { get; set; }

    /// <summary>The full appointment history, newest first.</summary>
    public List<PatientAppointmentItemViewModel> History { get; set; } = new();
}
