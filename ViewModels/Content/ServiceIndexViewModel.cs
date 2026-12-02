using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Content;

public class ServiceIndexViewModel
{
    public string? Search { get; set; }
    public PagedResult<ServiceItemViewModel> Result { get; set; } = new();
}
