namespace SmartClinic.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    /// <summary>Single place for the active flag (used for doctors and patients too).</summary>
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Inverse sides of the one-to-one relationships (null unless the user is a doctor / patient)
    public Doctor? DoctorProfile { get; set; }
    public Patient? PatientProfile { get; set; }
}
