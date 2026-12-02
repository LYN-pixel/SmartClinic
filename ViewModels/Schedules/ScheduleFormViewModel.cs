using System.ComponentModel.DataAnnotations;

namespace SmartClinic.ViewModels.Schedules;

/// <summary>Used by both Add and Edit (Id is 0 when adding).</summary>
public class ScheduleFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime? AvailableDate { get; set; }

    [Required(ErrorMessage = "Start time is required.")]
    [Display(Name = "Start time")]
    public TimeOnly? StartTime { get; set; }

    [Required(ErrorMessage = "End time is required.")]
    [Display(Name = "End time")]
    public TimeOnly? EndTime { get; set; }

    // int? so [Required] can tell "empty" from 0
    [Required(ErrorMessage = "Slot length is required.")]
    [Range(5, 240, ErrorMessage = "Slot length must be between 5 and 240 minutes.")]
    [Display(Name = "Slot length (minutes)")]
    public int? SlotMinutes { get; set; } = 30;

    [Display(Name = "Available for booking")]
    public bool IsAvailable { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime.HasValue && EndTime.HasValue && EndTime.Value <= StartTime.Value)
            yield return new ValidationResult("End time must be after start time.", new[] { nameof(EndTime) });
    }
}
