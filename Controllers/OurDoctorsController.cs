using Microsoft.AspNetCore.Mvc;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Directory;

namespace SmartClinic.Controllers;

// Public pages: anonymous visitors and every role may open them.
// Attribute routes give friendly URLs:  /our-doctors   and   /our-doctors/5
[Route("our-doctors")]
public class OurDoctorsController : Controller
{
    private const int PageSize = 9;

    private readonly IDoctorDirectoryService _directory;

    public OurDoctorsController(IDoctorDirectoryService directory)
    {
        _directory = directory;
    }

    // GET /our-doctors?search=layla&specialtyId=1&page=2
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int? specialtyId, int page = 1)
    {
        var model = new DoctorDirectoryIndexViewModel
        {
            SearchTerm = search,
            SpecialtyId = specialtyId,
            SpecialtyOptions = await _directory.GetSpecialtyOptionsAsync(),
            Result = await _directory.SearchAsync(search, specialtyId, page, PageSize)
        };

        return View(model);
    }

    // GET /our-doctors/5?date=2026-10-27
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Profile(int id, DateTime? date)
    {
        var model = await _directory.GetProfileAsync(
            id, date.HasValue ? DateOnly.FromDateTime(date.Value) : null);

        if (model is null)
            return NotFound();

        return View(model);
    }
}
