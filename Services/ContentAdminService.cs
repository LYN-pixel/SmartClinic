using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Services;

public class ContentAdminService : IContentAdminService
{
    private readonly ClinicDbContext _db;

    public ContentAdminService(ClinicDbContext db)
    {
        _db = db;
    }

    // =====================================================================
    //  Settings (the single record, Id = 1)
    // =====================================================================

    public async Task<SettingsFormViewModel> GetSettingsAsync()
    {
        var s = await _db.WebsiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (s is null)
            return new SettingsFormViewModel();

        return new SettingsFormViewModel
        {
            ClinicName = s.ClinicName,
            HeroTitle = s.HeroTitle,
            HeroText = s.HeroText,
            AboutText = s.AboutText,
            Address = s.Address,
            Phone = s.Phone,
            Email = s.Email,
            WorkingHours = s.WorkingHours
        };
    }

    public async Task<ServiceResult> UpdateSettingsAsync(SettingsFormViewModel model)
    {
        var settings = await _db.WebsiteSettings.FirstOrDefaultAsync();

        if (settings is null)
        {
            settings = new WebsiteSettings { Id = 1 };
            _db.WebsiteSettings.Add(settings);
        }

        settings.ClinicName = model.ClinicName.Trim();
        settings.HeroTitle = model.HeroTitle.Trim();
        settings.HeroText = model.HeroText.Trim();
        settings.AboutText = model.AboutText.Trim();
        settings.Address = model.Address.Trim();
        settings.Phone = model.Phone.Trim();
        settings.Email = model.Email.Trim();
        settings.WorkingHours = model.WorkingHours.Trim();

        await _db.SaveChangesAsync();
        return ServiceResult.Ok("Website settings saved. The public pages now show the new content.");
    }

    // =====================================================================
    //  Services
    // =====================================================================

    public async Task<PagedResult<ServiceItemViewModel>> SearchServicesAsync(string? search, int page, int pageSize)
    {
        var query = _db.Services.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.Title.Contains(term) || s.Description.Contains(term));
        }

        return await query
            .OrderBy(s => s.DisplayOrder).ThenBy(s => s.Title)
            .Select(s => new ServiceItemViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath,
                DisplayOrder = s.DisplayOrder
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<ServiceFormViewModel?> GetServiceForEditAsync(int id) =>
        await _db.Services
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new ServiceFormViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath,
                DisplayOrder = s.DisplayOrder
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult> CreateServiceAsync(ServiceFormViewModel model)
    {
        var title = model.Title.Trim();

        if (await _db.Services.AnyAsync(s => s.Title == title))
            return ServiceResult.Fail("A service with this title already exists.", nameof(model.Title));

        _db.Services.Add(new ClinicService
        {
            Title = title,
            Description = model.Description.Trim(),
            IconOrImagePath = string.IsNullOrWhiteSpace(model.IconOrImagePath) ? null : model.IconOrImagePath.Trim(),
            DisplayOrder = model.DisplayOrder
        });
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Service added.");
    }

    public async Task<ServiceResult> UpdateServiceAsync(ServiceFormViewModel model)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == model.Id);
        if (service is null)
            return ServiceResult.Fail("Service not found.");

        var title = model.Title.Trim();

        // ignore this service's own row, or saving without renaming would be rejected
        if (await _db.Services.AnyAsync(s => s.Title == title && s.Id != model.Id))
            return ServiceResult.Fail("A service with this title already exists.", nameof(model.Title));

        service.Title = title;
        service.Description = model.Description.Trim();
        service.IconOrImagePath = string.IsNullOrWhiteSpace(model.IconOrImagePath) ? null : model.IconOrImagePath.Trim();
        service.DisplayOrder = model.DisplayOrder;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Service updated.");
    }

    public async Task<ServiceResult> DeleteServiceAsync(int id)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service is null)
            return ServiceResult.Fail("Service not found.");

        _db.Services.Remove(service);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Service deleted.");
    }

    // =====================================================================
    //  Testimonials
    // =====================================================================

    public async Task<PagedResult<TestimonialItemViewModel>> SearchTestimonialsAsync(
        string? search, string? visibility, int page, int pageSize)
    {
        var query = _db.Testimonials.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t => t.PatientName.Contains(term) || t.Message.Contains(term));
        }

        if (visibility == "visible")
            query = query.Where(t => t.IsVisible);
        else if (visibility == "hidden")
            query = query.Where(t => !t.IsVisible);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TestimonialItemViewModel
            {
                Id = t.Id,
                PatientName = t.PatientName,
                Message = t.Message,
                Rating = t.Rating,
                IsVisible = t.IsVisible,
                CreatedAt = t.CreatedAt
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<TestimonialFormViewModel?> GetTestimonialForEditAsync(int id) =>
        await _db.Testimonials
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TestimonialFormViewModel
            {
                Id = t.Id,
                PatientName = t.PatientName,
                Message = t.Message,
                Rating = t.Rating,
                IsVisible = t.IsVisible
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult> CreateTestimonialAsync(TestimonialFormViewModel model)
    {
        _db.Testimonials.Add(new Testimonial
        {
            PatientName = model.PatientName.Trim(),
            Message = model.Message.Trim(),
            Rating = model.Rating,
            IsVisible = model.IsVisible,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Testimonial added.");
    }

    public async Task<ServiceResult> UpdateTestimonialAsync(TestimonialFormViewModel model)
    {
        var testimonial = await _db.Testimonials.FirstOrDefaultAsync(t => t.Id == model.Id);
        if (testimonial is null)
            return ServiceResult.Fail("Testimonial not found.");

        testimonial.PatientName = model.PatientName.Trim();
        testimonial.Message = model.Message.Trim();
        testimonial.Rating = model.Rating;
        testimonial.IsVisible = model.IsVisible;
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Testimonial updated.");
    }

    public async Task<ServiceResult> DeleteTestimonialAsync(int id)
    {
        var testimonial = await _db.Testimonials.FirstOrDefaultAsync(t => t.Id == id);
        if (testimonial is null)
            return ServiceResult.Fail("Testimonial not found.");

        _db.Testimonials.Remove(testimonial);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Testimonial deleted.");
    }
}
