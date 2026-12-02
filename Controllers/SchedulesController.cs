using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Schedules;

namespace SmartClinic.Controllers;

// A doctor manages only HIS OWN availability
[Authorize(Roles = RoleNames.Doctor)]
public class SchedulesController : Controller
{
    private const int PageSize = 10;

    private readonly IScheduleService _schedules;

    public SchedulesController(IScheduleService schedules)
    {
        _schedules = schedules;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /Schedules?date=2026-10-27&scope=upcoming&page=2
    [HttpGet]
    public async Task<IActionResult> Index(DateTime? date, string? scope, int page = 1)
    {
        var model = new ScheduleIndexViewModel
        {
            FilterDate = date,
            Scope = string.IsNullOrWhiteSpace(scope) ? "upcoming" : scope,
            Result = await _schedules.GetMySchedulesAsync(
                CurrentUserId,
                date.HasValue ? DateOnly.FromDateTime(date.Value) : null,
                scope, page, PageSize)
        };

        return View(model);
    }

    // GET /Schedules/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new ScheduleFormViewModel
        {
            AvailableDate = DateTime.Today,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(13, 0),
            SlotMinutes = 30
        });
    }

    // POST /Schedules/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ScheduleFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _schedules.AddAsync(CurrentUserId, model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // GET /Schedules/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _schedules.GetForEditAsync(CurrentUserId, id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    // POST /Schedules/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ScheduleFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _schedules.UpdateAsync(CurrentUserId, model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // POST /Schedules/Delete/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _schedules.DeleteAsync(CurrentUserId, id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
