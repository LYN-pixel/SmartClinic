using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IAppointmentService _appointments;
    private readonly IAdminDashboardService _adminDashboard;

    public DashboardController(IAppointmentService appointments, IAdminDashboardService adminDashboard)
    {
        _appointments = appointments;
        _adminDashboard = adminDashboard;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Admin()
    {
        var model = await _adminDashboard.GetAsync();
        return View(model);
    }

    [Authorize(Roles = RoleNames.Doctor)]
    public async Task<IActionResult> Doctor()
    {
        var model = await _appointments.GetDoctorDashboardAsync(CurrentUserId);
        return View(model);
    }

    [Authorize(Roles = RoleNames.Patient)]
    public async Task<IActionResult> Patient()
    {
        var model = await _appointments.GetPatientDashboardAsync(CurrentUserId);
        return View(model);
    }
}
