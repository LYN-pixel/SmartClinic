namespace SmartClinic.ViewModels.Appointments;

public class PatientDashboardViewModel
{
    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int AcceptedCount { get; set; }
    public int CompletedCount { get; set; }

    /// <summary>The next Pending / Accepted appointment in the future, or null.</summary>
    public PatientAppointmentItemViewModel? NextAppointment { get; set; }
}
