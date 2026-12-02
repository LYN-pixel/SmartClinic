using System.ComponentModel.DataAnnotations;

namespace SmartClinic.ViewModels.Specialties;

/// <summary>Used by both the Create and the Edit form (Id is 0 when creating).</summary>
public class SpecialtyFormViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Display(Name = "Specialty name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [MaxLength(260)]
    [Display(Name = "Icon or image")]
    public string? IconOrImagePath { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
