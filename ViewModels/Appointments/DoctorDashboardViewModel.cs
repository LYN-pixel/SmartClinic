namespace SmartClinic.ViewModels.Appointments;

public class DoctorDashboardViewModel
{
    public int TodayCount { get; set; }
    public int PendingCount { get; set; }
    public int AcceptedCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }

    /// <summary>The next Pending / Accepted appointments (today and later), earliest first.</summary>
    public List<DoctorAppointmentItemViewModel> Upcoming { get; set; } = new();
}
