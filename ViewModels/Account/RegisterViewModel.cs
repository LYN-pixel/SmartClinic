using System.ComponentModel.DataAnnotations;
using SmartClinic.Models.Enums;
using SmartClinic.Validation;

namespace SmartClinic.ViewModels.Account;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\d{8,15}$", ErrorMessage = "Phone number must be 8 to 15 digits, numbers only.")]
    [Display(Name = "Phone number")]
    public string Phone { get; set; } = string.Empty;

    // Nullable so [Required] can tell "nothing entered" from a real date
    [Required(ErrorMessage = "Date of birth is required.")]
    [PastDate]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    // Nullable so the "Select gender" option counts as empty
    [Required(ErrorMessage = "Please select a gender.")]
    public Gender? Gender { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,100}$",
        ErrorMessage = "Password must be at least 6 characters and contain a letter and a digit.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
