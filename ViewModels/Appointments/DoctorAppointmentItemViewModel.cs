using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Appointments;

public class DoctorAppointmentItemViewModel
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public string? Notes { get; set; }
    public AppointmentStatus Status { get; set; }

    // Which buttons to show (the service checks the same rules again: BR-09, BR-10)
    public bool CanAccept => Status == AppointmentStatus.Pending;
    public bool CanReject => Status == AppointmentStatus.Pending;
    public bool CanComplete => Status == AppointmentStatus.Accepted;
}
