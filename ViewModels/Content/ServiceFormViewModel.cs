using System.ComponentModel.DataAnnotations;

namespace SmartClinic.ViewModels.Content;

public class ServiceFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(260, ErrorMessage = "Icon must be 260 characters or fewer.")]
    [Display(Name = "Icon or image")]
    public string? IconOrImagePath { get; set; }

    [Range(0, 999, ErrorMessage = "Display order must be between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }
}
