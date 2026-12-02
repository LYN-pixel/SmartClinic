using Microsoft.AspNetCore.Mvc;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Components;

/// <summary>The footer of every page: clinic name, quick links, working hours, copyright.</summary>
public class SiteFooterViewComponent : ViewComponent
{
    private readonly ISiteContentService _content;

    public SiteFooterViewComponent(ISiteContentService content)
    {
        _content = content;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await _content.GetSettingsAsync();
        return View(settings);
    }
}
