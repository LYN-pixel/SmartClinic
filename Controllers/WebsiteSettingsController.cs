using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Controllers;

// One settings record: hero, about, contact details, working hours
[Authorize(Roles = RoleNames.Admin)]
public class WebsiteSettingsController : Controller
{
    private readonly IContentAdminService _content;

    public WebsiteSettingsController(IContentAdminService content)
    {
        _content = content;
    }

    // GET /WebsiteSettings/Edit
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        return View(await _content.GetSettingsAsync());
    }

    // POST /WebsiteSettings/Edit
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SettingsFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _content.UpdateSettingsAsync(model);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Edit));
    }
}
