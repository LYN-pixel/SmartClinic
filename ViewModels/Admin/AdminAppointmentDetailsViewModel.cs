using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Admin;

public class AdminAppointmentDetailsViewModel
{
    public int Id { get; set; }

    public string PatientName { get; set; } = string.Empty;
    public string PatientEmail { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;

    public string DoctorName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public bool CanCancel =>
        (Status == AppointmentStatus.Pending || Status == AppointmentStatus.Accepted)
        && Date.ToDateTime(Time) > DateTime.Now;
}
