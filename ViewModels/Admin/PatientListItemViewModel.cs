using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Admin;

public class PatientListItemViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public DateTime RegisteredAt { get; set; }
    public int AppointmentCount { get; set; }
    public bool IsActive { get; set; }
}
