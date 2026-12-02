using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Profiles;

namespace SmartClinic.Services;

public class ProfileService : IProfileService
{
    private const string DoctorImageFolder = "doctors";

    private readonly ClinicDbContext _db;
    private readonly IImageStorageService _images;

    public ProfileService(ClinicDbContext db, IImageStorageService images)
    {
        _db = db;
        _images = images;
    }

    // =====================================================================
    //  Doctor
    // =====================================================================

    public async Task<DoctorProfileFormViewModel?> GetDoctorAsync(int userId) =>
        await _db.Doctors
            .AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => new DoctorProfileFormViewModel
            {
                FullName = d.User.FullName,
                Phone = d.User.Phone,
                YearsOfExperience = d.YearsOfExperience,
                Biography = d.Biography,
                ConsultationInfo = d.ConsultationInfo,
                Email = d.User.Email,
                SpecialtyName = d.Specialty.Name,
                IsActive = d.User.IsActive,
                ExistingImagePath = d.ImagePath
            })
            .FirstOrDefaultAsync();

    public async Task FillDoctorReadOnlyAsync(int userId, DoctorProfileFormViewModel model)
    {
        // Used when the form is shown again after an error: these values are not posted, so reload them
        var current = await GetDoctorAsync(userId);
        if (current is null) return;

        model.Email = current.Email;
        model.SpecialtyName = current.SpecialtyName;
        model.IsActive = current.IsActive;
        model.ExistingImagePath = current.ExistingImagePath;
    }

    public async Task<ServiceResult> UpdateDoctorAsync(int userId, DoctorProfileFormViewModel model)
    {
        var doctor = await _db.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor is null)
            return ServiceResult.Fail("Doctor profile not found.");

        // Image first: a rejected file must not change anything else
        var oldImagePath = doctor.ImagePath;
        string? newImagePath = null;

        if (model.ImageFile is not null)
        {
            var upload = await _images.SaveAsync(model.ImageFile, DoctorImageFolder);
            if (!upload.Succeeded)
                return ServiceResult.Fail(upload.Message, nameof(model.ImageFile));

            newImagePath = upload.Path;
        }

        // Only the allowed fields are copied. RoleId, SpecialtyId and IsActive are never touched here.
        doctor.User.FullName = model.FullName.Trim();
        doctor.User.Phone = model.Phone.Trim();
        doctor.YearsOfExperience = model.YearsOfExperience;
        doctor.Biography = model.Biography?.Trim();
        doctor.ConsultationInfo = model.ConsultationInfo?.Trim();

        if (newImagePath is not null)
            doctor.ImagePath = newImagePath;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _images.Delete(newImagePath);
            throw;
        }

        if (newImagePath is not null)
            _images.Delete(oldImagePath);       // the old file is removed only after the save succeeded

        return ServiceResult.Ok("Your profile was updated.");
    }

    // =====================================================================
    //  Patient
    // =====================================================================

    public async Task<PatientProfileFormViewModel?> GetPatientAsync(int userId)
    {
        var patient = await _db.Patients
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new
            {
                p.User.FullName,
                p.User.Phone,
                p.User.Email,
                p.DateOfBirth,
                p.Gender
            })
            .FirstOrDefaultAsync();

        if (patient is null)
            return null;

        return new PatientProfileFormViewModel
        {
            FullName = patient.FullName,
            Phone = patient.Phone,
            Email = patient.Email,
            DateOfBirth = patient.DateOfBirth.ToDateTime(TimeOnly.MinValue),
            Gender = patient.Gender
        };
    }

    public async Task FillPatientReadOnlyAsync(int userId, PatientProfileFormViewModel model)
    {
        var current = await GetPatientAsync(userId);
        if (current is not null)
            model.Email = current.Email;
    }

    public async Task<ServiceResult> UpdatePatientAsync(int userId, PatientProfileFormViewModel model)
    {
        var patient = await _db.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient is null)
            return ServiceResult.Fail("Patient profile not found.");

        if (model.DateOfBirth is null || model.Gender is null)
            return ServiceResult.Fail("Please fill in all the fields.");

        var dateOfBirth = DateOnly.FromDateTime(model.DateOfBirth.Value);
        if (dateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            return ServiceResult.Fail("Date of birth must be in the past.", nameof(model.DateOfBirth));

        patient.User.FullName = model.FullName.Trim();
        patient.User.Phone = model.Phone.Trim();
        patient.DateOfBirth = dateOfBirth;
        patient.Gender = model.Gender.Value;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Your profile was updated.");
    }

    // =====================================================================
    //  Admin
    // =====================================================================

    public async Task<AdminProfileFormViewModel?> GetAdminAsync(int userId) =>
        await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.RoleId == RoleNames.AdminId)
            .Select(u => new AdminProfileFormViewModel
            {
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult> UpdateAdminAsync(int userId, AdminProfileFormViewModel model)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.RoleId == RoleNames.AdminId);
        if (user is null)
            return ServiceResult.Fail("Admin profile not found.");

        var email = model.Email.Trim().ToLowerInvariant();

        // unique among ALL users, ignoring this admin's own row
        if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != userId))
            return ServiceResult.Fail("This email is already registered.", nameof(model.Email));

        user.FullName = model.FullName.Trim();
        user.Email = email;
        user.Phone = model.Phone.Trim();

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // two people saving the same email at the same moment: the unique index stopped one of them
            if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != userId))
                return ServiceResult.Fail("This email is already registered.", nameof(model.Email));
            throw;
        }

        return ServiceResult.Ok("Your profile was updated.");
    }
}
