using System.ComponentModel.DataAnnotations;

namespace SmartClinic.ViewModels.Content;

public class TestimonialFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Patient name must be between 2 and 100 characters.")]
    [Display(Name = "Patient name")]
    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 1000 characters.")]
    public string Message { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; } = 5;

    [Display(Name = "Show on the Home page")]
    public bool IsVisible { get; set; } = true;
}
