using SmartClinic.Models.Enums;

namespace SmartClinic.Models;

public class Patient
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? ImagePath { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
