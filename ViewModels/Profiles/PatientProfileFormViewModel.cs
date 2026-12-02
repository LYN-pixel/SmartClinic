using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SmartClinic.Models.Enums;
using SmartClinic.Validation;

namespace SmartClinic.ViewModels.Profiles;

/// <summary>What a patient MAY change (section 12): name, phone, date of birth, gender (and the password on its own page).</summary>
public class PatientProfileFormViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\d{8,15}$", ErrorMessage = "Phone number must be 8 to 15 digits, numbers only.")]
    [Display(Name = "Phone number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    [PastDate]
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Please select a gender.")]
    public Gender? Gender { get; set; }

    // shown on the page, never saved from the form
    [ValidateNever] public string Email { get; set; } = string.Empty;
}
