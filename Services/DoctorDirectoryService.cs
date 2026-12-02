using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Directory;

namespace SmartClinic.Services;

public class DoctorDirectoryService : IDoctorDirectoryService
{
    private readonly ClinicDbContext _db;
    private readonly IScheduleService _schedules;

    public DoctorDirectoryService(ClinicDbContext db, IScheduleService schedules)
    {
        _db = db;
        _schedules = schedules;
    }

    public async Task<PagedResult<DoctorCardViewModel>> SearchAsync(
        string? searchTerm, int? specialtyId, int page, int pageSize)
    {
        // Deactivated doctors are hidden from the public site
        var query = _db.Doctors.AsNoTracking().Where(d => d.User.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(d => d.User.FullName.Contains(term));
        }

        if (specialtyId.HasValue)
            query = query.Where(d => d.SpecialtyId == specialtyId.Value);

        return await query
            .OrderBy(d => d.User.FullName)
            .Select(d => new DoctorCardViewModel
            {
                Id = d.Id,
                FullName = d.User.FullName,
                SpecialtyName = d.Specialty.Name,
                YearsOfExperience = d.YearsOfExperience,
                ImagePath = d.ImagePath,
                Biography = d.Biography
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<List<SelectListItem>> GetSpecialtyOptionsAsync() =>
        await _db.Specialties
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
            .ToListAsync();

    public async Task<DoctorProfileViewModel?> GetProfileAsync(int id, DateOnly? date)
    {
        var profile = await _db.Doctors
            .AsNoTracking()
            .Where(d => d.Id == id && d.User.IsActive)
            .Select(d => new DoctorProfileViewModel
            {
                Id = d.Id,
                FullName = d.User.FullName,
                SpecialtyName = d.Specialty.Name,
                YearsOfExperience = d.YearsOfExperience,
                Biography = d.Biography,
                ConsultationInfo = d.ConsultationInfo,
                ImagePath = d.ImagePath
            })
            .FirstOrDefaultAsync();

        if (profile is null)
            return null;

        profile.AvailableDates = await _schedules.GetAvailableDatesAsync(id);

        if (profile.AvailableDates.Count > 0)
        {
            // An unknown or empty date in the URL falls back to the first available date
            profile.SelectedDate = date.HasValue && profile.AvailableDates.Contains(date.Value)
                ? date.Value
                : profile.AvailableDates[0];

            profile.FreeSlots = await _schedules.GetFreeSlotsAsync(id, profile.SelectedDate.Value);
        }

        return profile;
    }
}
