using System.ComponentModel.DataAnnotations;

namespace SmartClinic.ViewModels.Content;

public class SettingsFormViewModel
{
    [Required(ErrorMessage = "Clinic name is required.")]
    [StringLength(100, ErrorMessage = "Clinic name must be 100 characters or fewer.")]
    [Display(Name = "Clinic name")]
    public string ClinicName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hero title is required.")]
    [StringLength(150, ErrorMessage = "Hero title must be 150 characters or fewer.")]
    [Display(Name = "Hero title")]
    public string HeroTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hero text is required.")]
    [StringLength(500, ErrorMessage = "Hero text must be 500 characters or fewer.")]
    [Display(Name = "Hero text")]
    public string HeroText { get; set; } = string.Empty;

    [Required(ErrorMessage = "About text is required.")]
    [StringLength(2000, ErrorMessage = "About text must be 2000 characters or fewer.")]
    [Display(Name = "About us text")]
    public string AboutText { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(250, ErrorMessage = "Address must be 250 characters or fewer.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^[0-9+\-\s]{6,20}$", ErrorMessage = "Phone may contain digits, spaces, + and - (6 to 20 characters).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200, ErrorMessage = "Email must be 200 characters or fewer.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Working hours are required.")]
    [StringLength(200, ErrorMessage = "Working hours must be 200 characters or fewer.")]
    [Display(Name = "Working hours")]
    public string WorkingHours { get; set; } = string.Empty;
}
