using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Controllers;

// /admin/appointments (friendly URLs; the doctor and patient controllers keep their own pages)
[Authorize(Roles = RoleNames.Admin)]
[Route("admin/appointments")]
public class AdminAppointmentsController : Controller
{
    private const int PageSize = 10;

    private readonly IAdminAppointmentService _appointments;

    public AdminAppointmentsController(IAdminAppointmentService appointments)
    {
        _appointments = appointments;
    }

    // GET /admin/appointments?search=layla&status=Pending&doctorId=1&from=2026-10-01&to=2026-10-31&page=2
    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? search, AppointmentStatus? status, int? doctorId, DateTime? from, DateTime? to, int page = 1)
    {
        var filter = new AdminAppointmentFilter
        {
            Search = search,
            Status = status,
            DoctorId = doctorId,
            From = from.HasValue ? DateOnly.FromDateTime(from.Value) : null,
            To = to.HasValue ? DateOnly.FromDateTime(to.Value) : null
        };

        var model = new AdminAppointmentIndexViewModel
        {
            Search = search,
            Status = status,
            DoctorId = doctorId,
            From = from,
            To = to,
            DoctorOptions = await _appointments.GetDoctorOptionsAsync(),
            Result = await _appointments.SearchAsync(filter, page, PageSize)
        };

        return View(model);
    }

    // GET /admin/appointments/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _appointments.GetDetailsAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    // POST /admin/appointments/5/cancel
    [HttpPost("{id:int}/cancel"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, bool fromDetails = false)
    {
        var result = await _appointments.CancelAsync(id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;

        return fromDetails
            ? RedirectToAction(nameof(Details), new { id })
            : RedirectToAction(nameof(Index));
    }
}
