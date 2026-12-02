using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Services.Interfaces;

/// <summary>What the admin edits to change the public site: settings record, services, testimonials.</summary>
public interface IContentAdminService
{
    // ----- settings (one record) -----
    Task<SettingsFormViewModel> GetSettingsAsync();
    Task<ServiceResult> UpdateSettingsAsync(SettingsFormViewModel model);

    // ----- services -----
    Task<PagedResult<ServiceItemViewModel>> SearchServicesAsync(string? search, int page, int pageSize);
    Task<ServiceFormViewModel?> GetServiceForEditAsync(int id);
    Task<ServiceResult> CreateServiceAsync(ServiceFormViewModel model);
    Task<ServiceResult> UpdateServiceAsync(ServiceFormViewModel model);
    Task<ServiceResult> DeleteServiceAsync(int id);

    // ----- testimonials -----
    Task<PagedResult<TestimonialItemViewModel>> SearchTestimonialsAsync(string? search, string? visibility, int page, int pageSize);
    Task<TestimonialFormViewModel?> GetTestimonialForEditAsync(int id);
    Task<ServiceResult> CreateTestimonialAsync(TestimonialFormViewModel model);
    Task<ServiceResult> UpdateTestimonialAsync(TestimonialFormViewModel model);
    Task<ServiceResult> DeleteTestimonialAsync(int id);
}
