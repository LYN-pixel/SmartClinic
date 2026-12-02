using SmartClinic.ViewModels.Content;

namespace SmartClinic.Services.Interfaces;

/// <summary>Reads everything the public pages show. Nothing on the public site is typed into a view.</summary>
public interface ISiteContentService
{
    Task<SiteSettingsViewModel> GetSettingsAsync();

    /// <param name="contactForm">Pass the form the visitor just submitted to show it again with its errors.</param>
    Task<HomePageViewModel> GetHomePageAsync(ContactFormViewModel? contactForm = null);
}
