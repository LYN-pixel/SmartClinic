namespace SmartClinic.ViewModels.Admin;

public class AdminDashboardViewModel
{
    // ----- the 8 statistic cards -----
    public int TotalDoctors { get; set; }
    public int TotalPatients { get; set; }
    public int TotalAppointments { get; set; }
    public int PendingCount { get; set; }
    public int AcceptedCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public int SpecialtiesCount { get; set; }

    // ----- chart data (all produced by database queries) -----
    public int Year { get; set; }

    /// <summary>12 numbers, January to December, for the current year.</summary>
    public List<int> AppointmentsByMonth { get; set; } = new();

    public List<string> StatusLabels { get; set; } = new();
    public List<int> StatusValues { get; set; } = new();

    public List<string> DoctorLabels { get; set; } = new();
    public List<int> DoctorValues { get; set; } = new();

    // ----- latest appointments table -----
    public List<AdminAppointmentItemViewModel> Latest { get; set; } = new();
}
