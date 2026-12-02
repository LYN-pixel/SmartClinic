using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Content;

public class TestimonialIndexViewModel
{
    public string? Search { get; set; }

    /// <summary>"visible", "hidden" or empty (all).</summary>
    public string? Visibility { get; set; }

    public PagedResult<TestimonialItemViewModel> Result { get; set; } = new();
}
