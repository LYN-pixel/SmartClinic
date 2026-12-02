using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Appointments;
using SmartClinic.ViewModels.Booking;

namespace SmartClinic.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ClinicDbContext _db;
    private readonly IScheduleService _schedules;

    public AppointmentService(ClinicDbContext db, IScheduleService schedules)
    {
        _db = db;
        _schedules = schedules;
    }

    // =====================================================================
    //  Booking
    // =====================================================================

    public async Task<BookingFormViewModel?> GetBookingPreviewAsync(int doctorId, DateOnly date, TimeOnly time)
    {
        var freeSlots = await _schedules.GetFreeSlotsAsync(doctorId, date);
        if (!freeSlots.Contains(time))
            return null;

        var model = new BookingFormViewModel
        {
            DoctorId = doctorId,
            Date = date.ToDateTime(TimeOnly.MinValue),
            Time = time
        };

        await FillDoctorSummaryAsync(model);
        return string.IsNullOrEmpty(model.DoctorName) ? null : model;
    }

    public async Task FillDoctorSummaryAsync(BookingFormViewModel model)
    {
        var doctor = await _db.Doctors
            .AsNoTracking()
            .Where(d => d.Id == model.DoctorId && d.User.IsActive)
            .Select(d => new
            {
                d.User.FullName,
                SpecialtyName = d.Specialty.Name,
                d.ConsultationInfo,
                d.ImagePath
            })
            .FirstOrDefaultAsync();

        if (doctor is null) return;

        model.DoctorName = doctor.FullName;
        model.SpecialtyName = doctor.SpecialtyName;
        model.ConsultationInfo = doctor.ConsultationInfo;
        model.ImagePath = doctor.ImagePath;
    }

    public async Task<ServiceResult> BookAsync(int patientUserId, BookingFormViewModel model)
    {
        if (model.Date is null || model.Time is null)
            return ServiceResult.Fail("Please choose a date and a time.");

        var date = DateOnly.FromDateTime(model.Date.Value);
        var time = model.Time.Value;

        // The patient comes from the LOGIN, never from the form (BR-07)
        var patientId = await _db.Patients
            .Where(p => p.UserId == patientUserId && p.User.IsActive)
            .Select(p => (int?)p.Id)
            .FirstOrDefaultAsync();
        if (patientId is null)
            return ServiceResult.Fail("Patient profile not found.");

        // BR-12: deactivated doctors cannot be booked
        var doctorIsActive = await _db.Doctors.AnyAsync(d => d.Id == model.DoctorId && d.User.IsActive);
        if (!doctorIsActive)
            return ServiceResult.Fail("This doctor is not available for booking.");

        // BR-04: not in the past
        if (date.ToDateTime(time) <= DateTime.Now)
            return ServiceResult.Fail("You cannot book a date and time in the past.");

        var sameSlot = Active(_db.Appointments).Where(a =>
            a.DoctorId == model.DoctorId && a.AppointmentDate == date && a.AppointmentTime == time);

        // BR-02: the same patient cannot book the same doctor at the same time twice
        if (await sameSlot.AnyAsync(a => a.PatientId == patientId.Value))
            return ServiceResult.Fail("You already booked this doctor at this date and time.");

        // BR-03: two patients cannot hold the same slot
        if (await sameSlot.AnyAsync())
            return ServiceResult.Fail("This time was just taken by another patient. Please choose another time.");

        // Extra safety: the patient cannot be in two places at once
        var patientBusy = await Active(_db.Appointments).AnyAsync(a =>
            a.PatientId == patientId.Value && a.AppointmentDate == date && a.AppointmentTime == time);
        if (patientBusy)
            return ServiceResult.Fail("You already have another appointment at this date and time.");

        // BR-01: the time must be published by the doctor (re-checked on the server, not only in the page)
        var freeSlots = await _schedules.GetFreeSlotsAsync(model.DoctorId, date);
        if (!freeSlots.Contains(time))
            return ServiceResult.Fail("This time is not available for this doctor.");

        _db.Appointments.Add(new Appointment
        {
            DoctorId = model.DoctorId,
            PatientId = patientId.Value,
            AppointmentDate = date,
            AppointmentTime = time,
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim(),
            Status = AppointmentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Two requests at the same moment: the unique index stopped the second one
            if (await sameSlot.AnyAsync())
                return ServiceResult.Fail("This time was just taken by another patient. Please choose another time.");
            throw;
        }

        return ServiceResult.Ok("Your appointment was booked and is waiting for the doctor's confirmation.");
    }

    // =====================================================================
    //  My Appointments (patient)
    // =====================================================================

    public async Task<PagedResult<PatientAppointmentItemViewModel>> GetPatientAppointmentsAsync(
        int patientUserId, AppointmentStatus? status, int page, int pageSize)
    {
        // Filtering by the logged-in user id is what makes "view only my own appointments" true (BR-07)
        var query = _db.Appointments
            .AsNoTracking()
            .Where(a => a.Patient.UserId == patientUserId);

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        return await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .Select(a => new PatientAppointmentItemViewModel
            {
                Id = a.Id,
                DoctorName = a.Doctor.User.FullName,
                SpecialtyName = a.Doctor.Specialty.Name,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Status = a.Status,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<ServiceResult> CancelByPatientAsync(int patientUserId, int appointmentId)
    {
        // BR-07: another patient's appointment is simply "not found"
        var appointment = await _db.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Patient.UserId == patientUserId);

        if (appointment is null)
            return ServiceResult.Fail("Appointment not found.");

        // BR-11: only Pending or Accepted ...
        if (appointment.Status != AppointmentStatus.Pending && appointment.Status != AppointmentStatus.Accepted)
            return ServiceResult.Fail("Only pending or accepted appointments can be cancelled.");

        // ... and only before its date and time
        if (appointment.AppointmentDate.ToDateTime(appointment.AppointmentTime) <= DateTime.Now)
            return ServiceResult.Fail("This appointment has already started and can no longer be cancelled.");

        // BR-12 (slot freed again): the unique index ignores Cancelled rows
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Your appointment was cancelled.");
    }

    // =====================================================================
    //  Patient dashboard
    // =====================================================================

    public async Task<PatientDashboardViewModel> GetPatientDashboardAsync(int patientUserId)
    {
        var mine = _db.Appointments.AsNoTracking().Where(a => a.Patient.UserId == patientUserId);

        // One GROUP BY query gives every number the cards need
        var counts = await mine
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Total = g.Count() })
            .ToListAsync();

        int CountOf(AppointmentStatus status) => counts.FirstOrDefault(c => c.Status == status)?.Total ?? 0;

        var today = DateOnly.FromDateTime(DateTime.Today);
        var nowTime = TimeOnly.FromDateTime(DateTime.Now);

        var next = await mine
            .Where(a => (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Accepted)
                        && (a.AppointmentDate > today || (a.AppointmentDate == today && a.AppointmentTime > nowTime)))
            .OrderBy(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime)
            .Select(a => new PatientAppointmentItemViewModel
            {
                Id = a.Id,
                DoctorName = a.Doctor.User.FullName,
                SpecialtyName = a.Doctor.Specialty.Name,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Status = a.Status,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            })
            .FirstOrDefaultAsync();

        return new PatientDashboardViewModel
        {
            TotalCount = counts.Sum(c => c.Total),
            PendingCount = CountOf(AppointmentStatus.Pending),
            AcceptedCount = CountOf(AppointmentStatus.Accepted),
            CompletedCount = CountOf(AppointmentStatus.Completed),
            NextAppointment = next
        };
    }

    // =====================================================================
    //  Doctor: dashboard, list, decisions
    // =====================================================================

    public async Task<DoctorDashboardViewModel> GetDoctorDashboardAsync(int doctorUserId)
    {
        // BR-05 / BR-06: every query is limited to the logged-in doctor's own appointments
        var mine = _db.Appointments.AsNoTracking().Where(a => a.Doctor.UserId == doctorUserId);

        var counts = await mine
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Total = g.Count() })
            .ToListAsync();

        int CountOf(AppointmentStatus status) => counts.FirstOrDefault(c => c.Status == status)?.Total ?? 0;

        var today = DateOnly.FromDateTime(DateTime.Today);

        // "Today's appointments": today's visits that are still on (not rejected or cancelled)
        var todayCount = await Active(mine).CountAsync(a => a.AppointmentDate == today);

        var upcoming = await mine
            .Where(a => (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Accepted)
                        && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime)
            .Take(10)
            .Select(a => new DoctorAppointmentItemViewModel
            {
                Id = a.Id,
                PatientName = a.Patient.User.FullName,
                PatientPhone = a.Patient.User.Phone,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Notes = a.Notes,
                Status = a.Status
            })
            .ToListAsync();

        return new DoctorDashboardViewModel
        {
            TodayCount = todayCount,
            PendingCount = CountOf(AppointmentStatus.Pending),
            AcceptedCount = CountOf(AppointmentStatus.Accepted),
            CompletedCount = CountOf(AppointmentStatus.Completed),
            CancelledCount = CountOf(AppointmentStatus.Cancelled),
            Upcoming = upcoming
        };
    }

    public async Task<PagedResult<DoctorAppointmentItemViewModel>> GetDoctorAppointmentsAsync(
        int doctorUserId, AppointmentStatus? status, int page, int pageSize)
    {
        var query = _db.Appointments
            .AsNoTracking()
            .Where(a => a.Doctor.UserId == doctorUserId);

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        return await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .Select(a => new DoctorAppointmentItemViewModel
            {
                Id = a.Id,
                PatientName = a.Patient.User.FullName,
                PatientPhone = a.Patient.User.Phone,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Notes = a.Notes,
                Status = a.Status
            })
            .ToPagedResultAsync(page, pageSize);
    }

    // The three decisions. The allowed starting status is checked on the server (BR-09, BR-10):
    //   Accept   : Pending  -> Accepted
    //   Reject   : Pending  -> Rejected  (the slot becomes free again)
    //   Complete : Accepted -> Completed
    // Completed, Rejected and Cancelled can never go back, because no rule starts from them.
    public Task<ServiceResult> AcceptAsync(int doctorUserId, int appointmentId) =>
        ChangeStatusAsync(doctorUserId, appointmentId,
            AppointmentStatus.Pending, AppointmentStatus.Accepted,
            "Only a pending appointment can be accepted.", "Appointment accepted.");

    public Task<ServiceResult> RejectAsync(int doctorUserId, int appointmentId) =>
        ChangeStatusAsync(doctorUserId, appointmentId,
            AppointmentStatus.Pending, AppointmentStatus.Rejected,
            "Only a pending appointment can be rejected.", "Appointment rejected. The time is free again.");

    public Task<ServiceResult> CompleteAsync(int doctorUserId, int appointmentId) =>
        ChangeStatusAsync(doctorUserId, appointmentId,
            AppointmentStatus.Accepted, AppointmentStatus.Completed,
            "Only an accepted appointment can be completed.", "Appointment marked as completed.");

    private async Task<ServiceResult> ChangeStatusAsync(
        int doctorUserId, int appointmentId,
        AppointmentStatus requiredStatus, AppointmentStatus newStatus,
        string wrongStatusMessage, string successMessage)
    {
        // BR-05 / BR-06: another doctor's appointment is simply "not found"
        var appointment = await _db.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Doctor.UserId == doctorUserId);

        if (appointment is null)
            return ServiceResult.Fail("Appointment not found.");

        if (appointment.Status != requiredStatus)
            return ServiceResult.Fail(wrongStatusMessage);

        appointment.Status = newStatus;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok(successMessage);
    }

    // =====================================================================
    //  Helper
    // =====================================================================

    /// <summary>Appointments that still occupy a slot (Rejected and Cancelled free it).</summary>
    private static IQueryable<Appointment> Active(IQueryable<Appointment> query) =>
        query.Where(a => a.Status != AppointmentStatus.Rejected && a.Status != AppointmentStatus.Cancelled);
}
