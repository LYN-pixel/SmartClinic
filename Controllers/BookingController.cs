using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Booking;

namespace SmartClinic.Controllers;

// Only patients book. An anonymous visitor is sent to Login first and comes back here afterwards.
[Authorize(Roles = RoleNames.Patient)]
public class BookingController : Controller
{
    private readonly IAppointmentService _appointments;

    public BookingController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /Booking/Create?doctorId=1&date=2026-10-27&time=09:00   (the confirmation step)
    [HttpGet]
    public async Task<IActionResult> Create(int doctorId, DateTime? date, TimeOnly? time)
    {
        if (date is null || time is null)
            return RedirectToAction("Profile", "OurDoctors", new { id = doctorId });

        var model = await _appointments.GetBookingPreviewAsync(
            doctorId, DateOnly.FromDateTime(date.Value), time.Value);

        if (model is null)
        {
            TempData["Error"] = "That time is no longer available. Please choose another one.";
            return RedirectToAction("Profile", "OurDoctors", new { id = doctorId });
        }

        return View(model);
    }

    // POST /Booking/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _appointments.FillDoctorSummaryAsync(model);
            return View(model);
        }

        var result = await _appointments.BookAsync(CurrentUserId, model);

        if (!result.Succeeded)
        {
            // The slot was taken, is in the past, ...: send the patient back to pick another one
            TempData["Error"] = result.Message;
            return RedirectToAction("Profile", "OurDoctors", new { id = model.DoctorId });
        }

        TempData["Success"] = result.Message;
        return RedirectToAction("Index", "MyAppointments");
    }
}
