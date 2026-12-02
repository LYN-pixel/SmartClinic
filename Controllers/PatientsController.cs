using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Controllers;

// Admin screens for patients. There is no Create: patients register themselves (PAT-05).
[Authorize(Roles = RoleNames.Admin)]
public class PatientsController : Controller
{
    private const int PageSize = 10;

    private readonly IAdminPatientService _patients;

    public PatientsController(IAdminPatientService patients)
    {
        _patients = patients;
    }

    // GET /Patients?search=rania&status=active&page=2
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        var model = new PatientIndexViewModel
        {
            Search = search,
            Status = status,
            Result = await _patients.SearchAsync(search, status, page, PageSize)
        };

        return View(model);
    }

    // GET /Patients/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _patients.GetDetailsAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    // POST /Patients/ToggleActive/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, bool isActive, bool fromDetails = false)
    {
        var result = await _patients.SetActiveAsync(id, isActive);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;

        return fromDetails
            ? RedirectToAction(nameof(Details), new { id })
            : RedirectToAction(nameof(Index));
    }
}
