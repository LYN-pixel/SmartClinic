using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Specialties;

namespace SmartClinic.Services.Interfaces;

public interface ISpecialtyService
{
    Task<PagedResult<SpecialtyListItemViewModel>> SearchAsync(string? searchTerm, int page, int pageSize);

    Task<SpecialtyListItemViewModel?> GetDetailsAsync(int id);

    Task<SpecialtyFormViewModel?> GetForEditAsync(int id);

    Task<ServiceResult> CreateAsync(SpecialtyFormViewModel model);
    Task<ServiceResult> UpdateAsync(SpecialtyFormViewModel model);
    Task<ServiceResult> DeleteAsync(int id);
}
