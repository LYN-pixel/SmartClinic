using SmartClinic.Models.Enums;

namespace SmartClinic.ViewModels.Doctors;

public class DoctorDetailsViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? Biography { get; set; }
    public string? ConsultationInfo { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Upcoming availability windows (today and later).</summary>
    public List<ScheduleItem> Schedules { get; set; } = new();

    /// <summary>All five statuses are always present (0 when there are none).</summary>
    public Dictionary<AppointmentStatus, int> AppointmentCounts { get; set; } = new();

    public class ScheduleItem
    {
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int SlotMinutes { get; set; }
        public bool IsAvailable { get; set; }
    }
}
