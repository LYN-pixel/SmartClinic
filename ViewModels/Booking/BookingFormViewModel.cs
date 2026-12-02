using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SmartClinic.ViewModels.Booking;

/// <summary>The confirmation step: doctor + date + time come from the chosen slot, the patient adds optional notes.</summary>
public class BookingFormViewModel
{
    [Required]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Please choose a date.")]
    [DataType(DataType.Date)]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Please choose a time.")]
    public TimeOnly? Time { get; set; }

    [StringLength(500, ErrorMessage = "Notes must be 500 characters or fewer.")]
    [Display(Name = "Notes for the doctor (optional)")]
    public string? Notes { get; set; }

    // Display only: filled by the server, not posted by the form
    [ValidateNever] public string DoctorName { get; set; } = string.Empty;
    [ValidateNever] public string SpecialtyName { get; set; } = string.Empty;
    [ValidateNever] public string? ConsultationInfo { get; set; }
    [ValidateNever] public string? ImagePath { get; set; }
}
