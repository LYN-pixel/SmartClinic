using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;
using SmartClinic.ViewModels.Directory;

namespace SmartClinic.Services;

public class SiteContentService : ISiteContentService
{
    private readonly ClinicDbContext _db;

    public SiteContentService(ClinicDbContext db)
    {
        _db = db;
    }

    public async Task<SiteSettingsViewModel> GetSettingsAsync()
    {
        var settings = await _db.WebsiteSettings.AsNoTracking().FirstOrDefaultAsync();

        // Only used if somebody deleted the settings row by hand
        if (settings is null)
            return new SiteSettingsViewModel { ClinicName = "Clinic" };

        return new SiteSettingsViewModel
        {
            ClinicName = settings.ClinicName,
            HeroTitle = settings.HeroTitle,
            HeroText = settings.HeroText,
            AboutText = settings.AboutText,
            Address = settings.Address,
            Phone = settings.Phone,
            Email = settings.Email,
            WorkingHours = settings.WorkingHours
        };
    }

    public async Task<HomePageViewModel> GetHomePageAsync(ContactFormViewModel? contactForm = null)
    {
        var model = new HomePageViewModel
        {
            Settings = await GetSettingsAsync(),
            ContactForm = contactForm ?? new ContactFormViewModel()
        };

        // Specialty cards (active ones). Each card links to the doctor list filtered by that specialty.
        model.Specialties = await _db.Specialties
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SpecialtyCardViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath
            })
            .ToListAsync();

        // A few ACTIVE doctors: the most experienced first
        model.FeaturedDoctors = await _db.Doctors
            .AsNoTracking()
            .Where(d => d.User.IsActive)
            .OrderByDescending(d => d.YearsOfExperience).ThenBy(d => d.User.FullName)
            .Take(3)
            .Select(d => new DoctorCardViewModel
            {
                Id = d.Id,
                FullName = d.User.FullName,
                SpecialtyName = d.Specialty.Name,
                YearsOfExperience = d.YearsOfExperience,
                ImagePath = d.ImagePath,
                Biography = d.Biography
            })
            .ToListAsync();

        model.Services = await _db.Services
            .AsNoTracking()
            .OrderBy(s => s.DisplayOrder).ThenBy(s => s.Title)
            .Select(s => new ServiceItemViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath,
                DisplayOrder = s.DisplayOrder
            })
            .ToListAsync();

        // Only testimonials the admin marked as visible
        model.Testimonials = await _db.Testimonials
            .AsNoTracking()
            .Where(t => t.IsVisible)
            .OrderByDescending(t => t.CreatedAt)
            .Take(6)
            .Select(t => new TestimonialItemViewModel
            {
                Id = t.Id,
                PatientName = t.PatientName,
                Message = t.Message,
                Rating = t.Rating,
                IsVisible = t.IsVisible,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return model;
    }
}
