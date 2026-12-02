using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SmartClinic.ViewModels.Profiles;

/// <summary>
/// What a doctor MAY change (section 12): picture, name, phone, biography, years of experience, consultation info.
/// Role, specialty and active status are not here on purpose: a property that does not exist cannot be over-posted.
/// </summary>
public class DoctorProfileFormViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\d{8,15}$", ErrorMessage = "Phone number must be 8 to 15 digits, numbers only.")]
    [Display(Name = "Phone number")]
    public string Phone { get; set; } = string.Empty;

    [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60.")]
    [Display(Name = "Years of experience")]
    public int YearsOfExperience { get; set; }

    [StringLength(2000, ErrorMessage = "Biography must be 2000 characters or fewer.")]
    public string? Biography { get; set; }

    [StringLength(500, ErrorMessage = "Consultation information must be 500 characters or fewer.")]
    [Display(Name = "Consultation information")]
    public string? ConsultationInfo { get; set; }

    [Display(Name = "Profile image")]
    public IFormFile? ImageFile { get; set; }

    // ----- shown on the page, never posted or saved from the form -----
    [ValidateNever] public string Email { get; set; } = string.Empty;
    [ValidateNever] public string SpecialtyName { get; set; } = string.Empty;
    [ValidateNever] public bool IsActive { get; set; }
    [ValidateNever] public string? ExistingImagePath { get; set; }
}
