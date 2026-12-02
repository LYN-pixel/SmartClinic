using Microsoft.AspNetCore.Mvc.Rendering;
using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Doctors;

namespace SmartClinic.Services.Interfaces;

public interface IDoctorService
{
    /// <summary>One page of doctors. Search (name) and specialty filter work together.</summary>
    Task<PagedResult<DoctorListItemViewModel>> SearchAsync(string? searchTerm, int? specialtyId, int page, int pageSize);

    Task<DoctorDetailsViewModel?> GetDetailsAsync(int id);
    Task<DoctorFormViewModel?> GetForEditAsync(int id);

    /// <summary>Active specialties for a dropdown. When editing, also include the doctor's current one even if inactive.</summary>
    Task<List<SelectListItem>> GetSpecialtyOptionsAsync(int? alwaysIncludeSpecialtyId = null);

    Task<ServiceResult> CreateAsync(DoctorFormViewModel model);
    Task<ServiceResult> UpdateAsync(DoctorFormViewModel model);
    Task<ServiceResult> SetActiveAsync(int id, bool isActive);
    Task<ServiceResult> DeleteAsync(int id);
}
