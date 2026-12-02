using System.ComponentModel.DataAnnotations;

namespace SmartClinic.ViewModels.Profiles;

/// <summary>What an admin MAY change (section 12): name, email, phone (and the password on its own page).</summary>
public class AdminProfileFormViewModel
{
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
}
