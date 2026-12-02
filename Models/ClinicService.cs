namespace SmartClinic.Models;

/// <summary>
/// A service shown on the public website (table name: Services).
/// Named ClinicService to avoid confusion with the "Services" folder (business-logic classes).
/// </summary>
public class ClinicService
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconOrImagePath { get; set; }
    public int DisplayOrder { get; set; }
}
