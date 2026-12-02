using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Doctors;
using SmartClinic.ViewModels.Specialties;

namespace SmartClinic.Services;

public class DoctorService : IDoctorService
{
    private const string ImageFolder = "doctors";

    private readonly ClinicDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly IImageStorageService _images;

    public DoctorService(ClinicDbContext db, IPasswordHasher<User> hasher, IImageStorageService images)
    {
        _db = db;
        _hasher = hasher;
        _images = images;
    }

    public async Task<PagedResult<DoctorListItemViewModel>> SearchAsync(
        string? searchTerm, int? specialtyId, int page, int pageSize)
    {
        var query = _db.Doctors.AsNoTracking().Include(d => d.User).Include(d => d.Specialty).AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(d => d.User.FullName.Contains(term));
        }
        if (specialtyId.HasValue)
        {
            query = query.Where(d => d.SpecialtyId == specialtyId.Value);
        }

        query = query.OrderBy(d => d.User.FullName);

        var projectedQuery = query.Select(d => new DoctorListItemViewModel
        {
            Id = d.Id,
            ImagePath = d.ImagePath,
            FullName = d.User.FullName,
            Email = d.User.Email,
            Phone = d.User.Phone,
            SpecialtyName = d.Specialty.Name,
            YearsOfExperience = d.YearsOfExperience,
            IsActive = d.User.IsActive
        });

        return await projectedQuery.ToPagedResultAsync(page, pageSize);
    }

    public async Task<DoctorDetailsViewModel?> GetDetailsAsync(int id)
    {
        
        var doctor = await _db.Doctors
            .AsNoTracking()
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .Where(d => d.Id == id)
            .Select(d => new DoctorDetailsViewModel
            {
                Id = d.Id,
                FullName = d.User.FullName,
                Email = d.User.Email,
                Phone = d.User.Phone,
                SpecialtyName = d.Specialty.Name,
                YearsOfExperience = d.YearsOfExperience,
                Biography = d.Biography,
                ConsultationInfo = d.ConsultationInfo,
                ImagePath = d.ImagePath,
                IsActive = d.User.IsActive,
                Schedules = new List<DoctorDetailsViewModel.ScheduleItem>(),
                AppointmentCounts = new Dictionary<AppointmentStatus, int>()
            })
            .FirstOrDefaultAsync();

        if (doctor is null) return null;

       
        var today = DateOnly.FromDateTime(DateTime.Today);

        doctor.Schedules = await _db.DoctorSchedules
        .AsNoTracking()
        .Where(s => s.DoctorId == id && s.AvailableDate >= today)
        .OrderBy(s => s.AvailableDate)
        .ThenBy(s => s.StartTime)
        .Select(s => new DoctorDetailsViewModel.ScheduleItem
        {
            Date = s.AvailableDate,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            SlotMinutes = s.SlotMinutes,
            IsAvailable = s.IsAvailable
        })
        .ToListAsync();
        
        var counts = await _db.Appointments
        .AsNoTracking()
        .Where(a => a.DoctorId == id)
        .GroupBy(a => a.Status)
        .Select(g => new { Status = g.Key, Total = g.Count() })
        .ToListAsync();

        foreach (var status in Enum.GetValues<AppointmentStatus>())
        {
            doctor.AppointmentCounts[status] = counts.FirstOrDefault(c => c.Status == status)?.Total ?? 0;
        }

        return doctor;
    }

    public async Task<DoctorFormViewModel?> GetForEditAsync(int id)
    {
        var model = await _db.Doctors
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DoctorFormViewModel
            {
                Id = d.Id,
                FullName = d.User.FullName,
                Email = d.User.Email,
                Phone = d.User.Phone,
                SpecialtyId = d.SpecialtyId,
                YearsOfExperience = d.YearsOfExperience,
                Biography = d.Biography,
                ConsultationInfo = d.ConsultationInfo,
                IsActive = d.User.IsActive,
                ExistingImagePath = d.ImagePath
            })
            .FirstOrDefaultAsync();

        if (model is null) return null;

        model.SpecialtyOptions = await GetSpecialtyOptionsAsync(model.SpecialtyId);

        return model;
    }

    public async Task<List<SelectListItem>> GetSpecialtyOptionsAsync(int? alwaysIncludeSpecialtyId = null)
    {
        return await _db.Specialties
            .AsNoTracking()
            .Where(s => s.IsActive || s.Id == alwaysIncludeSpecialtyId)
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            })
            .ToListAsync();
    }

    public async Task<ServiceResult> CreateAsync(DoctorFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
            return ServiceResult.Fail("Password is required.", nameof(model.Password));

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return ServiceResult.Fail("This email is already registered.", nameof(model.Email));

        var specialtyIsValid = await _db.Specialties
            .AnyAsync(s => s.Id == model.SpecialtyId && s.IsActive);
        if (!specialtyIsValid)
            return ServiceResult.Fail("Please select a valid specialty.", nameof(model.SpecialtyId));

        string? imagePath = null;
        if (model.ImageFile is not null)
        {
            var upload = await _images.SaveAsync(model.ImageFile, ImageFolder);
            if (!upload.Succeeded)
                return ServiceResult.Fail(upload.Message, nameof(model.ImageFile));

            imagePath = upload.Path;
        }

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = email,
            Phone = model.Phone.Trim(),
            RoleId = RoleNames.DoctorId,
            IsActive = model.IsActive,
            CreatedAt = DateTime.Now
        };
        user.PasswordHash = _hasher.HashPassword(user, model.Password);

        var doctor = new Doctor
        {
            User = user,
            SpecialtyId = model.SpecialtyId!.Value,
            YearsOfExperience = model.YearsOfExperience,
            Biography = model.Biography?.Trim(),
            ConsultationInfo = model.ConsultationInfo?.Trim(),
            ImagePath = imagePath
        };

        _db.Doctors.Add(doctor);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _images.Delete(imagePath);

            if (await _db.Users.AnyAsync(u => u.Email == email))
                return ServiceResult.Fail("This email is already registered.", nameof(model.Email));

            throw;
        }

        return ServiceResult.Ok("Doctor created.");
    }

    public async Task<ServiceResult> UpdateAsync(DoctorFormViewModel model)
    {
        var doctor = await _db.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == model.Id);
        if (doctor is null)
            return ServiceResult.Fail("Doctor not found.");

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != doctor.UserId))
            return ServiceResult.Fail("This email is already registered.", nameof(model.Email));

        var specialtyIsValid = await _db.Specialties
            .AnyAsync(s => s.Id == model.SpecialtyId && (s.IsActive || s.Id == doctor.SpecialtyId));
        if (!specialtyIsValid)
            return ServiceResult.Fail("Please select a valid specialty.", nameof(model.SpecialtyId));

        var oldImagePath = doctor.ImagePath;
        string? newImagePath = null;

        if (model.ImageFile is not null)
        {
            var upload = await _images.SaveAsync(model.ImageFile, ImageFolder);
            if (!upload.Succeeded)
                return ServiceResult.Fail(upload.Message, nameof(model.ImageFile));

            newImagePath = upload.Path;
        }

        doctor.User.FullName = model.FullName.Trim();
        doctor.User.Email = email;
        doctor.User.Phone = model.Phone.Trim();
        doctor.User.IsActive = model.IsActive;

        if (!string.IsNullOrWhiteSpace(model.Password))
            doctor.User.PasswordHash = _hasher.HashPassword(doctor.User, model.Password);

        doctor.SpecialtyId = model.SpecialtyId!.Value;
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

            if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != doctor.UserId))
                return ServiceResult.Fail("This email is already registered.", nameof(model.Email));

            throw;
        }

        if (newImagePath is not null)
            _images.Delete(oldImagePath);

        return ServiceResult.Ok("Doctor updated.");
    }

    public async Task<ServiceResult> SetActiveAsync(int id, bool isActive)
    {
        var doctor = await _db.Doctors.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        doctor.User.IsActive = isActive;
        _db.Update(doctor);

        await _db.SaveChangesAsync();

        return ServiceResult.Ok(isActive ? "Doctor activated." : "Doctor deactivated.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var doctor = await _db.Doctors.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        if (doctor is null)
        {
            return ServiceResult.Fail("Doctor not found.");
        }

        var appointmentsCount = await _db.Appointments.CountAsync(x => x.DoctorId == id);

        if (appointmentsCount > 0)
            return ServiceResult.Fail($"The doctor has {appointmentsCount} appointment(s), cannot be deleted, deactivate instead.");

        var imagePath = doctor.ImagePath;

        _db.Doctors.Remove(doctor);
        _db.Users.Remove(doctor.User);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Fail("The doctor could not be deleted because related data exists. Deactivate instead.");
        }

        _images.Delete(imagePath);

        return ServiceResult.Ok("Doctor deleted.");
    }
}
