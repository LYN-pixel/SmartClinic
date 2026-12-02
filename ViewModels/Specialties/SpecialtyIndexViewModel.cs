using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Specialties;

/// <summary>Everything the Index page needs: the search text the admin typed and the rows found.</summary>
public class SpecialtyIndexViewModel
{
    public string? SearchTerm { get; set; }
    public PagedResult<SpecialtyListItemViewModel> Result { get; set; } = new();
}
