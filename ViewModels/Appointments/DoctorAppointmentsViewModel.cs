using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Appointments;

public class DoctorAppointmentsViewModel
{
    public AppointmentStatus? Status { get; set; }
    public PagedResult<DoctorAppointmentItemViewModel> Result { get; set; } = new();
}
