using Microsoft.AspNetCore.Mvc.Rendering;
using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Directory;

namespace SmartClinic.Services.Interfaces;

/// <summary>The public side of doctors: only ACTIVE doctors are ever returned (BR-12).</summary>
public interface IDoctorDirectoryService
{
    Task<PagedResult<DoctorCardViewModel>> SearchAsync(string? searchTerm, int? specialtyId, int page, int pageSize);
    Task<List<SelectListItem>> GetSpecialtyOptionsAsync();

    /// <summary>Profile + available dates + free slots of the chosen date. Null when the doctor is missing or inactive.</summary>
    Task<DoctorProfileViewModel?> GetProfileAsync(int id, DateOnly? date);
}
