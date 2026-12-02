using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Admin;

public class PatientIndexViewModel
{
    public string? Search { get; set; }

    /// <summary>"active", "inactive" or empty (all).</summary>
    public string? Status { get; set; }

    public PagedResult<PatientListItemViewModel> Result { get; set; } = new();
}
