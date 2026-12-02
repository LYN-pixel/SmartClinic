using Microsoft.AspNetCore.Mvc.Rendering;
using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Doctors;

public class DoctorIndexViewModel
{
    public string? SearchTerm { get; set; }
    public int? SpecialtyId { get; set; }

    /// <summary>Items of the "All specialties" filter dropdown.</summary>
    public List<SelectListItem> SpecialtyOptions { get; set; } = new();

    public PagedResult<DoctorListItemViewModel> Result { get; set; } = new();
}
