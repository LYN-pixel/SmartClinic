using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SmartClinic.ViewModels.Doctors;

/// <summary>Used by both Create and Edit (Id is 0 when creating).</summary>
public class DoctorFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200, ErrorMessage = "Email must be 200 characters or fewer.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\d{8,15}$", ErrorMessage = "Phone number must be 8 to 15 digits, numbers only.")]
    [Display(Name = "Phone number")]
    public string Phone { get; set; } = string.Empty;

    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,100}$",
        ErrorMessage = "Password must be at least 6 characters and contain a letter and a digit.")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Please select a specialty.")]
    [Display(Name = "Specialty")]
    public int? SpecialtyId { get; set; }

    [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60.")]
    [Display(Name = "Years of experience")]
    public int YearsOfExperience { get; set; }

    [StringLength(2000, ErrorMessage = "Biography must be 2000 characters or fewer.")]
    public string? Biography { get; set; }

    [StringLength(500, ErrorMessage = "Consultation information must be 500 characters or fewer.")]
    [Display(Name = "Consultation information")]
    public string? ConsultationInfo { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Profile image")]
    public IFormFile? ImageFile { get; set; }

    public string? ExistingImagePath { get; set; }

    // Not posted by the form: without [ValidateNever] the model would be invalid ("field is required")
    [ValidateNever]
    public List<SelectListItem> SpecialtyOptions { get; set; } = new();
}