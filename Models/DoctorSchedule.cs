namespace SmartClinic.Models;

/// <summary>
/// One availability window for a doctor on one date (e.g. 09:00-13:00, 30-minute slots).
/// Individual slots are calculated from this row minus booked appointments, not stored.
/// </summary>
public class DoctorSchedule
{
    public int Id { get; set; }

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public DateOnly AvailableDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotMinutes { get; set; } = 30;
    public bool IsAvailable { get; set; } = true;
}
