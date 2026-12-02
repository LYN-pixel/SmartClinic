using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Appointments;

public class PatientAppointmentsViewModel
{
    public AppointmentStatus? Status { get; set; }
    public PagedResult<PatientAppointmentItemViewModel> Result { get; set; } = new();
}
