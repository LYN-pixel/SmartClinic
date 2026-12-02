using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Appointments;

public class PatientAppointmentItemViewModel
{
    public int Id { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>BR-11: only Pending or Accepted, and only before the appointment time. The service checks again.</summary>
    public bool CanCancel =>
        (Status == AppointmentStatus.Pending || Status == AppointmentStatus.Accepted)
        && Date.ToDateTime(Time) > DateTime.Now;
}
