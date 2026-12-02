using Microsoft.AspNetCore.Mvc;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Components;

/// <summary>Writes the clinic name from the settings record (used by the navbar brand).</summary>
public class ClinicNameViewComponent : ViewComponent
{
    private readonly ISiteContentService _content;

    public ClinicNameViewComponent(ISiteContentService content)
    {
        _content = content;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await _content.GetSettingsAsync();
        return Content(settings.ClinicName);
    }
}
