using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Specialties;

namespace SmartClinic.Controllers;

// Only the Admin role may open any action of this controller
[Authorize(Roles = RoleNames.Admin)]
public class SpecialtiesController : Controller
{
    private readonly ISpecialtyService _specialties;

    public SpecialtiesController(ISpecialtyService specialties)
    {
        _specialties = specialties;
    }

    // GET /Specialties?search=card
    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
    {
        var model = new SpecialtyIndexViewModel
        {
            SearchTerm = search,
            Result = await _specialties.SearchAsync(search, page, pageSize)
        };
        return View(model);
    }

    // GET /Specialties/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _specialties.GetDetailsAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    // GET /Specialties/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new SpecialtyFormViewModel());
    }

    // POST /Specialties/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SpecialtyFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _specialties.CreateAsync(model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // GET /Specialties/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _specialties.GetForEditAsync(id);

        if (model is null)
            return NotFound();

        return View(model);
    }

    // POST /Specialties/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SpecialtyFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _specialties.UpdateAsync(model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // POST /Specialties/Delete/5   (never delete with a GET request)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _specialties.DeleteAsync(id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
