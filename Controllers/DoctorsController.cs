using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Doctors;

namespace SmartClinic.Controllers;

// Admin screens for doctors. (The public doctor list gets its own controller later.)
[Authorize(Roles = RoleNames.Admin)]
public class DoctorsController : Controller
{
    private const int PageSize = 10;

    private readonly IDoctorService _doctors;

    public DoctorsController(IDoctorService doctors)
    {
        _doctors = doctors;
    }

    // GET /Doctors?search=layla&specialtyId=1&page=2
    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? specialtyId, int page = 1)
    {
        var model = new DoctorIndexViewModel
        {
            SearchTerm = search,
            SpecialtyId = specialtyId,
            SpecialtyOptions = await _doctors.GetSpecialtyOptionsAsync(),
            Result = await _doctors.SearchAsync(search, specialtyId, page, PageSize)
        };

        return View(model);
    }

    // GET /Doctors/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _doctors.GetDetailsAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    // GET /Doctors/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new DoctorFormViewModel
        {
            SpecialtyOptions = await _doctors.GetSpecialtyOptionsAsync()
        };

        return View(model);
    }

    // POST /Doctors/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DoctorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.SpecialtyOptions = await _doctors.GetSpecialtyOptionsAsync(model.SpecialtyId);
            return View(model);
        }

        var result = await _doctors.CreateAsync(model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            model.SpecialtyOptions = await _doctors.GetSpecialtyOptionsAsync(model.SpecialtyId);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // GET /Doctors/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _doctors.GetForEditAsync(id);

        if (model is null)
            return NotFound();

        return View(model);
    }

    // POST /Doctors/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DoctorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.SpecialtyOptions = await _doctors.GetSpecialtyOptionsAsync(model.SpecialtyId);
            return View(model);
        }

        var result = await _doctors.UpdateAsync(model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            model.SpecialtyOptions = await _doctors.GetSpecialtyOptionsAsync(model.SpecialtyId);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // POST /Doctors/ToggleActive/5   (the Activate / Deactivate button)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, bool isActive)
    {
        var result = await _doctors.SetActiveAsync(id, isActive);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // POST /Doctors/Delete/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _doctors.DeleteAsync(id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
