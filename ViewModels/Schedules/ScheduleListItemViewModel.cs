namespace SmartClinic.ViewModels.Schedules;

/// <summary>One row of the doctor's "My schedule" table.</summary>
public class ScheduleListItemViewModel
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotMinutes { get; set; }
    public bool IsAvailable { get; set; }

    // Filled by the service after the page is loaded
    public int TotalSlots { get; set; }
    public int BookedSlots { get; set; }

    /// <summary>Edit and Delete are allowed only for future windows without booked appointments.</summary>
    public bool CanModify => BookedSlots == 0 && Date >= DateOnly.FromDateTime(DateTime.Today);
}
