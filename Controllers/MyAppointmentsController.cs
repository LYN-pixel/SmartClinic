using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Appointments;

namespace SmartClinic.Controllers;

[Authorize(Roles = RoleNames.Patient)]
public class MyAppointmentsController : Controller
{
    private const int PageSize = 10;

    private readonly IAppointmentService _appointments;

    public MyAppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /MyAppointments?status=Pending&page=2
    [HttpGet]
    public async Task<IActionResult> Index(AppointmentStatus? status, int page = 1)
    {
        var model = new PatientAppointmentsViewModel
        {
            Status = status,
            Result = await _appointments.GetPatientAppointmentsAsync(CurrentUserId, status, page, PageSize)
        };

        return View(model);
    }

    // POST /MyAppointments/Cancel/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _appointments.CancelByPatientAsync(CurrentUserId, id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
