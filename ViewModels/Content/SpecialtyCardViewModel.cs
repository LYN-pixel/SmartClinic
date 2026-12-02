namespace SmartClinic.ViewModels.Content;

public class SpecialtyCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>A Bootstrap icon class (bi-heart-pulse) or an image path.</summary>
    public string? IconOrImagePath { get; set; }
}
