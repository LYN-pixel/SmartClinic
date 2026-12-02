using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Appointments;

namespace SmartClinic.Controllers;

// A doctor sees and decides ONLY on his own appointments (the service filters by the logged-in user id)
[Authorize(Roles = RoleNames.Doctor)]
public class DoctorAppointmentsController : Controller
{
    private const int PageSize = 10;

    private readonly IAppointmentService _appointments;

    public DoctorAppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /DoctorAppointments?status=Pending&page=2
    [HttpGet]
    public async Task<IActionResult> Index(AppointmentStatus? status, int page = 1)
    {
        var model = new DoctorAppointmentsViewModel
        {
            Status = status,
            Result = await _appointments.GetDoctorAppointmentsAsync(CurrentUserId, status, page, PageSize)
        };

        return View(model);
    }

    // The three buttons. Each one is a POST with an anti-forgery token and a confirmation in the view.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int id, bool fromDashboard = false) =>
        Finish(await _appointments.AcceptAsync(CurrentUserId, id), fromDashboard);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, bool fromDashboard = false) =>
        Finish(await _appointments.RejectAsync(CurrentUserId, id), fromDashboard);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id, bool fromDashboard = false) =>
        Finish(await _appointments.CompleteAsync(CurrentUserId, id), fromDashboard);

    private IActionResult Finish(ServiceResult result, bool fromDashboard)
    {
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;

        return fromDashboard
            ? RedirectToAction("Doctor", "Dashboard")
            : RedirectToAction(nameof(Index));
    }
}
