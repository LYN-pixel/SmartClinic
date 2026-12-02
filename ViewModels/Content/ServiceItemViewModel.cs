namespace SmartClinic.ViewModels.Content;

public class ServiceItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconOrImagePath { get; set; }
    public int DisplayOrder { get; set; }
}
