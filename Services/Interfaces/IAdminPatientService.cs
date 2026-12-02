using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Services.Interfaces;

public interface IAdminPatientService
{
    Task<PagedResult<PatientListItemViewModel>> SearchAsync(string? search, string? status, int page, int pageSize);
    Task<PatientDetailsViewModel?> GetDetailsAsync(int id);
    Task<ServiceResult> SetActiveAsync(int id, bool isActive);
}
