using System.ComponentModel.DataAnnotations;

namespace SmartClinic.Validation;

/// <summary>The date must be before today (used for date of birth).</summary>
public class PastDateAttribute : ValidationAttribute
{
    public PastDateAttribute() : base("Date of birth must be in the past.") { }

    public override bool IsValid(object? value)
    {
        if (value is null) return true;          // [Required] reports an empty value
        return value is DateTime date && date.Date < DateTime.Today;
    }
}
