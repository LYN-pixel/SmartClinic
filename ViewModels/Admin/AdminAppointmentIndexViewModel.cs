using Microsoft.AspNetCore.Mvc.Rendering;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Admin;

public class AdminAppointmentIndexViewModel
{
    public string? Search { get; set; }
    public AppointmentStatus? Status { get; set; }
    public int? DoctorId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    public List<SelectListItem> DoctorOptions { get; set; } = new();
    public PagedResult<AdminAppointmentItemViewModel> Result { get; set; } = new();

    public bool HasFilter =>
        !string.IsNullOrWhiteSpace(Search) || Status.HasValue || DoctorId.HasValue || From.HasValue || To.HasValue;
}
