using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Admin;

public class AdminAppointmentItemViewModel
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>Cancel is shown only for Pending / Accepted appointments that have not started. The service checks again.</summary>
    public bool CanCancel =>
        (Status == AppointmentStatus.Pending || Status == AppointmentStatus.Accepted)
        && Date.ToDateTime(Time) > DateTime.Now;
}
