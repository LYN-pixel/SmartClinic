using Microsoft.AspNetCore.Mvc.Rendering;
using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Directory;

public class DoctorDirectoryIndexViewModel
{
    public string? SearchTerm { get; set; }
    public int? SpecialtyId { get; set; }
    public List<SelectListItem> SpecialtyOptions { get; set; } = new();
    public PagedResult<DoctorCardViewModel> Result { get; set; } = new();
}
