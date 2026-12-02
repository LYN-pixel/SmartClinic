using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Controllers;

// Admin CRUD for the services shown on the Home page
[Authorize(Roles = RoleNames.Admin)]
public class ClinicServicesController : Controller
{
    private const int PageSize = 10;

    private readonly IContentAdminService _content;

    public ClinicServicesController(IContentAdminService content)
    {
        _content = content;
    }

    // GET /ClinicServices?search=check&page=2
    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var model = new ServiceIndexViewModel
        {
            Search = search,
            Result = await _content.SearchServicesAsync(search, page, PageSize)
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult Create() => View(new ServiceFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _content.CreateServiceAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _content.GetServiceForEditAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ServiceFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _content.UpdateServiceAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _content.DeleteServiceAsync(id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
