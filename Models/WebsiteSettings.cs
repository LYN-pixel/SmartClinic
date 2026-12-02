namespace SmartClinic.Models;

/// <summary>Single-row table (Id is always 1) holding the public website texts.</summary>
public class WebsiteSettings
{
    public int Id { get; set; } = 1;
    public string ClinicName { get; set; } = string.Empty;
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroText { get; set; } = string.Empty;
    public string AboutText { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
}
