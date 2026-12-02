using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Services;

public class AdminAppointmentService : IAdminAppointmentService
{
    private readonly ClinicDbContext _db;

    public AdminAppointmentService(ClinicDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<AdminAppointmentItemViewModel>> SearchAsync(
        AdminAppointmentFilter filter, int page, int pageSize)
    {
        var query = _db.Appointments.AsNoTracking().AsQueryable();

        // Every filter is added to the SAME query, so they combine freely
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(a =>
                a.Patient.User.FullName.Contains(term) ||
                a.Doctor.User.FullName.Contains(term));
        }

        if (filter.Status.HasValue)
        {
            var status = filter.Status.Value;
            query = query.Where(a => a.Status == status);
        }

        if (filter.DoctorId.HasValue)
        {
            var doctorId = filter.DoctorId.Value;
            query = query.Where(a => a.DoctorId == doctorId);
        }

        if (filter.From.HasValue)
        {
            var from = filter.From.Value;
            query = query.Where(a => a.AppointmentDate >= from);
        }

        if (filter.To.HasValue)
        {
            var to = filter.To.Value;
            query = query.Where(a => a.AppointmentDate <= to);
        }

        return await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .Select(a => new AdminAppointmentItemViewModel
            {
                Id = a.Id,
                PatientName = a.Patient.User.FullName,
                DoctorName = a.Doctor.User.FullName,
                SpecialtyName = a.Doctor.Specialty.Name,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<AdminAppointmentDetailsViewModel?> GetDetailsAsync(int id) =>
        await _db.Appointments
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AdminAppointmentDetailsViewModel
            {
                Id = a.Id,
                PatientName = a.Patient.User.FullName,
                PatientEmail = a.Patient.User.Email,
                PatientPhone = a.Patient.User.Phone,
                DoctorName = a.Doctor.User.FullName,
                SpecialtyName = a.Doctor.Specialty.Name,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Status = a.Status,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult> CancelAsync(int id)
    {
        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (appointment is null)
            return ServiceResult.Fail("Appointment not found.");

        // Same rule as for the patient (BR-11): only Pending or Accepted ...
        if (appointment.Status != AppointmentStatus.Pending && appointment.Status != AppointmentStatus.Accepted)
            return ServiceResult.Fail("Only pending or accepted appointments can be cancelled.");

        // ... and only before it starts
        if (appointment.AppointmentDate.ToDateTime(appointment.AppointmentTime) <= DateTime.Now)
            return ServiceResult.Fail("This appointment has already started and can no longer be cancelled.");

        appointment.Status = AppointmentStatus.Cancelled;   // the slot is free again (BR-12)
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Appointment cancelled.");
    }

    public async Task<List<SelectListItem>> GetDoctorOptionsAsync() =>
        await _db.Doctors
            .AsNoTracking()
            .OrderBy(d => d.User.FullName)
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.User.FullName })
            .ToListAsync();
}
