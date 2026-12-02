using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Admin;
using SmartClinic.ViewModels.Appointments;

namespace SmartClinic.Services;

public class AdminPatientService : IAdminPatientService
{
    private readonly ClinicDbContext _db;

    public AdminPatientService(ClinicDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<PatientListItemViewModel>> SearchAsync(
        string? search, string? status, int page, int pageSize)
    {
        var query = _db.Patients.AsNoTracking().AsQueryable();

        // PAT-03: partial match on name, email or phone
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.User.FullName.Contains(term) ||
                p.User.Email.Contains(term) ||
                p.User.Phone.Contains(term));
        }

        if (status == "active")
            query = query.Where(p => p.User.IsActive);
        else if (status == "inactive")
            query = query.Where(p => !p.User.IsActive);

        return await query
            .OrderBy(p => p.User.FullName)
            .Select(p => new PatientListItemViewModel
            {
                Id = p.Id,
                FullName = p.User.FullName,
                Email = p.User.Email,
                Phone = p.User.Phone,
                Gender = p.Gender,
                DateOfBirth = p.DateOfBirth,
                RegisteredAt = p.User.CreatedAt,
                AppointmentCount = p.Appointments.Count,     // counted in SQL, no loop
                IsActive = p.User.IsActive
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<PatientDetailsViewModel?> GetDetailsAsync(int id)
    {
        var patient = await _db.Patients
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PatientDetailsViewModel
            {
                Id = p.Id,
                FullName = p.User.FullName,
                Email = p.User.Email,
                Phone = p.User.Phone,
                Gender = p.Gender,
                DateOfBirth = p.DateOfBirth,
                RegisteredAt = p.User.CreatedAt,
                IsActive = p.User.IsActive
            })
            .FirstOrDefaultAsync();

        if (patient is null)
            return null;

        // PAT-02: the full appointment history, newest first
        patient.History = await _db.Appointments
            .AsNoTracking()
            .Where(a => a.PatientId == id)
            .OrderByDescending(a => a.AppointmentDate).ThenByDescending(a => a.AppointmentTime)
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
            .ToListAsync();

        return patient;
    }

    public async Task<ServiceResult> SetActiveAsync(int id, bool isActive)
    {
        var patient = await _db.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);
        if (patient is null)
            return ServiceResult.Fail("Patient not found.");

        // PAT-04: a deactivated patient cannot log in. Existing appointments stay in the history.
        patient.User.IsActive = isActive;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok(isActive ? "Patient activated." : "Patient deactivated.");
    }
}
