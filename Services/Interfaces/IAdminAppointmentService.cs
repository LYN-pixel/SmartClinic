using Microsoft.AspNetCore.Mvc.Rendering;
using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Services.Interfaces;

public interface IAdminAppointmentService
{
    Task<PagedResult<AdminAppointmentItemViewModel>> SearchAsync(AdminAppointmentFilter filter, int page, int pageSize);
    Task<AdminAppointmentDetailsViewModel?> GetDetailsAsync(int id);
    Task<ServiceResult> CancelAsync(int id);
    Task<List<SelectListItem>> GetDoctorOptionsAsync();
}
