using SmartClinic.ViewModels.Directory;

namespace SmartClinic.ViewModels.Content;

/// <summary>Everything the public Home page shows. All of it comes from the database.</summary>
public class HomePageViewModel
{
    public SiteSettingsViewModel Settings { get; set; } = new();
    public List<SpecialtyCardViewModel> Specialties { get; set; } = new();
    public List<DoctorCardViewModel> FeaturedDoctors { get; set; } = new();
    public List<ServiceItemViewModel> Services { get; set; } = new();
    public List<TestimonialItemViewModel> Testimonials { get; set; } = new();

    /// <summary>Kept here so a failed submit shows the form again with the visitor's text still in it.</summary>
    public ContactFormViewModel ContactForm { get; set; } = new();
}
