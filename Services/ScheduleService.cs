using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Schedules;

namespace SmartClinic.Services;

public class ScheduleService : IScheduleService
{
    private readonly ClinicDbContext _db;

    public ScheduleService(ClinicDbContext db)
    {
        _db = db;
    }

    // =====================================================================
    //  Doctor screens
    // =====================================================================

    public async Task<PagedResult<ScheduleListItemViewModel>> GetMySchedulesAsync(
        int doctorUserId, DateOnly? date, string? scope, int page, int pageSize)
    {
        var doctorId = await GetDoctorIdAsync(doctorUserId);
        if (doctorId is null)
            return new PagedResult<ScheduleListItemViewModel>();

        var id = doctorId.Value;
        var today = DateOnly.FromDateTime(DateTime.Today);

        var query = _db.DoctorSchedules.AsNoTracking().Where(s => s.DoctorId == id);
        IOrderedQueryable<DoctorSchedule> ordered;

        if (date.HasValue)
        {
            var day = date.Value;
            ordered = query
                .Where(s => s.AvailableDate == day)
                .OrderBy(s => s.StartTime);
        }
        else if (scope == "past")
        {
            ordered = query
                .Where(s => s.AvailableDate < today)
                .OrderByDescending(s => s.AvailableDate).ThenBy(s => s.StartTime);
        }
        else if (scope == "all")
        {
            ordered = query
                .OrderByDescending(s => s.AvailableDate).ThenBy(s => s.StartTime);
        }
        else   // "upcoming" (default)
        {
            ordered = query
                .Where(s => s.AvailableDate >= today)
                .OrderBy(s => s.AvailableDate).ThenBy(s => s.StartTime);
        }

        var result = await ordered
            .Select(s => new ScheduleListItemViewModel
            {
                Id = s.Id,
                Date = s.AvailableDate,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                SlotMinutes = s.SlotMinutes,
                IsAvailable = s.IsAvailable
            })
            .ToPagedResultAsync(page, pageSize);

        // Booked appointments for the dates on this page: ONE query, counted in memory
        var dates = result.Items.Select(i => i.Date).Distinct().ToList();

        var booked = await Active(_db.Appointments.AsNoTracking())
            .Where(a => a.DoctorId == id && dates.Contains(a.AppointmentDate))
            .Select(a => new { a.AppointmentDate, a.AppointmentTime })
            .ToListAsync();

        foreach (var item in result.Items)
        {
            item.TotalSlots = GenerateSlots(item.StartTime, item.EndTime, item.SlotMinutes).Count();
            item.BookedSlots = booked.Count(b =>
                b.AppointmentDate == item.Date &&
                b.AppointmentTime >= item.StartTime &&
                b.AppointmentTime < item.EndTime);
        }

        return result;
    }

    public async Task<ScheduleFormViewModel?> GetForEditAsync(int doctorUserId, int scheduleId)
    {
        var doctorId = await GetDoctorIdAsync(doctorUserId);
        if (doctorId is null) return null;

        var schedule = await _db.DoctorSchedules
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.DoctorId == doctorId.Value);

        if (schedule is null) return null;

        return new ScheduleFormViewModel
        {
            Id = schedule.Id,
            AvailableDate = schedule.AvailableDate.ToDateTime(TimeOnly.MinValue),
            StartTime = schedule.StartTime,
            EndTime = schedule.EndTime,
            SlotMinutes = schedule.SlotMinutes,
            IsAvailable = schedule.IsAvailable
        };
    }

    public async Task<ServiceResult> AddAsync(int doctorUserId, ScheduleFormViewModel model)
    {
        var doctorId = await GetDoctorIdAsync(doctorUserId);
        if (doctorId is null)
            return ServiceResult.Fail("Doctor profile not found.");

        if (!TryReadForm(model, out var date, out var start, out var end, out var slotMinutes))
            return ServiceResult.Fail("Please fill in all the fields.");

        var invalid = ValidateWindow(date, start, end, slotMinutes);
        if (invalid is not null) return invalid;

        if (await OverlapsAsync(doctorId.Value, date, start, end, excludeScheduleId: null))
            return ServiceResult.Fail(
                "This time overlaps with another availability you already published for that day.",
                nameof(model.StartTime));

        _db.DoctorSchedules.Add(new DoctorSchedule
        {
            DoctorId = doctorId.Value,
            AvailableDate = date,
            StartTime = start,
            EndTime = end,
            SlotMinutes = slotMinutes,
            IsAvailable = model.IsAvailable
        });
        await _db.SaveChangesAsync();

        var slotCount = GenerateSlots(start, end, slotMinutes).Count();
        return ServiceResult.Ok($"Availability added. {slotCount} bookable slot(s) were generated.");
    }

    public async Task<ServiceResult> UpdateAsync(int doctorUserId, ScheduleFormViewModel model)
    {
        var doctorId = await GetDoctorIdAsync(doctorUserId);
        if (doctorId is null)
            return ServiceResult.Fail("Doctor profile not found.");

        // The doctor's own id is part of the filter: another doctor's schedule is simply "not found"
        var schedule = await _db.DoctorSchedules
            .FirstOrDefaultAsync(s => s.Id == model.Id && s.DoctorId == doctorId.Value);
        if (schedule is null)
            return ServiceResult.Fail("Availability not found.");

        if (schedule.AvailableDate < DateOnly.FromDateTime(DateTime.Today))
            return ServiceResult.Fail("Past availability cannot be changed.");

        // Rule SCH-02: not allowed while appointments are booked inside the ORIGINAL window
        var booked = await CountBookedAsync(doctorId.Value, schedule.AvailableDate, schedule.StartTime, schedule.EndTime);
        if (booked > 0)
            return ServiceResult.Fail(
                $"This availability already has {booked} booked appointment(s) and cannot be changed.");

        if (!TryReadForm(model, out var date, out var start, out var end, out var slotMinutes))
            return ServiceResult.Fail("Please fill in all the fields.");

        var invalid = ValidateWindow(date, start, end, slotMinutes);
        if (invalid is not null) return invalid;

        if (await OverlapsAsync(doctorId.Value, date, start, end, excludeScheduleId: schedule.Id))
            return ServiceResult.Fail(
                "This time overlaps with another availability you already published for that day.",
                nameof(model.StartTime));

        schedule.AvailableDate = date;
        schedule.StartTime = start;
        schedule.EndTime = end;
        schedule.SlotMinutes = slotMinutes;
        schedule.IsAvailable = model.IsAvailable;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Availability updated.");
    }

    public async Task<ServiceResult> DeleteAsync(int doctorUserId, int scheduleId)
    {
        var doctorId = await GetDoctorIdAsync(doctorUserId);
        if (doctorId is null)
            return ServiceResult.Fail("Doctor profile not found.");

        var schedule = await _db.DoctorSchedules
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.DoctorId == doctorId.Value);
        if (schedule is null)
            return ServiceResult.Fail("Availability not found.");

        // Rule SCH-03: only when no appointment is booked inside it
        var booked = await CountBookedAsync(doctorId.Value, schedule.AvailableDate, schedule.StartTime, schedule.EndTime);
        if (booked > 0)
            return ServiceResult.Fail(
                $"This availability has {booked} booked appointment(s) and cannot be deleted.");

        _db.DoctorSchedules.Remove(schedule);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Availability deleted.");
    }

    // =====================================================================
    //  Used by the public profile and the booking flow
    // =====================================================================

    public async Task<List<TimeOnly>> GetFreeSlotsAsync(int doctorId, DateOnly date)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today || !await IsDoctorActiveAsync(doctorId))
            return new List<TimeOnly>();

        var windows = await _db.DoctorSchedules
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId && s.AvailableDate == date && s.IsAvailable)
            .Select(s => new { s.StartTime, s.EndTime, s.SlotMinutes })
            .ToListAsync();

        if (windows.Count == 0)
            return new List<TimeOnly>();

        var taken = await Active(_db.Appointments.AsNoTracking())
            .Where(a => a.DoctorId == doctorId && a.AppointmentDate == date)
            .Select(a => a.AppointmentTime)
            .ToListAsync();

        var takenSet = taken.ToHashSet();
        var now = TimeOnly.FromDateTime(DateTime.Now);

        return windows
            .SelectMany(w => GenerateSlots(w.StartTime, w.EndTime, w.SlotMinutes))
            .Where(t => !takenSet.Contains(t))
            .Where(t => date > today || t > now)       // slots earlier today are gone
            .Distinct()
            .OrderBy(t => t)
            .ToList();
    }

    public async Task<List<DateOnly>> GetAvailableDatesAsync(int doctorId, int daysAhead = 60)
    {
        if (!await IsDoctorActiveAsync(doctorId))
            return new List<DateOnly>();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var last = today.AddDays(daysAhead);
        var now = TimeOnly.FromDateTime(DateTime.Now);

        var windows = await _db.DoctorSchedules
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId && s.IsAvailable
                        && s.AvailableDate >= today && s.AvailableDate <= last)
            .ToListAsync();

        if (windows.Count == 0)
            return new List<DateOnly>();

        var taken = await Active(_db.Appointments.AsNoTracking())
            .Where(a => a.DoctorId == doctorId && a.AppointmentDate >= today && a.AppointmentDate <= last)
            .Select(a => new { a.AppointmentDate, a.AppointmentTime })
            .ToListAsync();

        var takenSet = taken.Select(t => (t.AppointmentDate, t.AppointmentTime)).ToHashSet();

        bool IsFree(DateOnly day, TimeOnly time) =>
            !takenSet.Contains((day, time)) && (day > today || time > now);

        return windows
            .Where(w => GenerateSlots(w.StartTime, w.EndTime, w.SlotMinutes).Any(t => IsFree(w.AvailableDate, t)))
            .Select(w => w.AvailableDate)
            .Distinct()
            .OrderBy(d => d)
            .ToList();
    }

    // =====================================================================
    //  Helpers
    // =====================================================================

    /// <summary>Appointments that still occupy a slot (Rejected and Cancelled free it).</summary>
    private static IQueryable<Appointment> Active(IQueryable<Appointment> query) =>
        query.Where(a => a.Status != AppointmentStatus.Rejected && a.Status != AppointmentStatus.Cancelled);

    /// <summary>Start times of the slots inside a window. Uses minutes so it can never wrap past midnight.</summary>
    private static IEnumerable<TimeOnly> GenerateSlots(TimeOnly start, TimeOnly end, int slotMinutes)
    {
        var startMinute = start.Hour * 60 + start.Minute;
        var endMinute = end.Hour * 60 + end.Minute;

        for (var minute = startMinute; minute + slotMinutes <= endMinute; minute += slotMinutes)
            yield return new TimeOnly(minute / 60, minute % 60);
    }

    private async Task<int?> GetDoctorIdAsync(int doctorUserId) =>
        await _db.Doctors
            .Where(d => d.UserId == doctorUserId)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync();

    private Task<bool> IsDoctorActiveAsync(int doctorId) =>
        _db.Doctors.AnyAsync(d => d.Id == doctorId && d.User.IsActive);

    private Task<int> CountBookedAsync(int doctorId, DateOnly date, TimeOnly start, TimeOnly end) =>
        Active(_db.Appointments).CountAsync(a =>
            a.DoctorId == doctorId &&
            a.AppointmentDate == date &&
            a.AppointmentTime >= start &&
            a.AppointmentTime < end);

    /// <summary>Two windows overlap when each one starts before the other ends.</summary>
    private Task<bool> OverlapsAsync(int doctorId, DateOnly date, TimeOnly start, TimeOnly end, int? excludeScheduleId) =>
        _db.DoctorSchedules.AnyAsync(s =>
            s.DoctorId == doctorId &&
            s.AvailableDate == date &&
            s.Id != excludeScheduleId &&
            start < s.EndTime &&
            end > s.StartTime);

    private static bool TryReadForm(ScheduleFormViewModel model,
        out DateOnly date, out TimeOnly start, out TimeOnly end, out int slotMinutes)
    {
        date = default; start = default; end = default; slotMinutes = 0;

        if (model.AvailableDate is null || model.StartTime is null ||
            model.EndTime is null || model.SlotMinutes is null)
            return false;

        date = DateOnly.FromDateTime(model.AvailableDate.Value);
        start = model.StartTime.Value;
        end = model.EndTime.Value;
        slotMinutes = model.SlotMinutes.Value;
        return true;
    }

    /// <summary>The server never trusts the browser: the same rules as the form, plus the date rules. Null means valid.</summary>
    private static ServiceResult? ValidateWindow(DateOnly date, TimeOnly start, TimeOnly end, int slotMinutes)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (date < today)
            return ServiceResult.Fail("The date cannot be in the past.", nameof(ScheduleFormViewModel.AvailableDate));

        if (end <= start)
            return ServiceResult.Fail("End time must be after start time.", nameof(ScheduleFormViewModel.EndTime));

        if (slotMinutes < 5 || slotMinutes > 240)
            return ServiceResult.Fail("Slot length must be between 5 and 240 minutes.", nameof(ScheduleFormViewModel.SlotMinutes));

        var windowMinutes = (end.Hour * 60 + end.Minute) - (start.Hour * 60 + start.Minute);
        if (windowMinutes < slotMinutes)
            return ServiceResult.Fail("The time window must be long enough for at least one slot.", nameof(ScheduleFormViewModel.EndTime));

        if (date == today && end <= TimeOnly.FromDateTime(DateTime.Now))
            return ServiceResult.Fail("This time has already passed today.", nameof(ScheduleFormViewModel.EndTime));

        return null;
    }
}
