namespace SmartClinic.ViewModels.Content;

/// <summary>The single settings record, as the public pages use it.</summary>
public class SiteSettingsViewModel
{
    public string ClinicName { get; set; } = string.Empty;
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroText { get; set; } = string.Empty;
    public string AboutText { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
}
