using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Admin;

/// <summary>All filters of the admin appointment list. They can be combined freely.</summary>
public class AdminAppointmentFilter
{
    public string? Search { get; set; }
    public AppointmentStatus? Status { get; set; }
    public int? DoctorId { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}
