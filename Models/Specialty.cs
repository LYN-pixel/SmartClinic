namespace SmartClinic.Models;

public class Specialty
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Bootstrap Icons class (e.g. "bi-heart-pulse") or an uploaded image path.</summary>
    public string? IconOrImagePath { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
