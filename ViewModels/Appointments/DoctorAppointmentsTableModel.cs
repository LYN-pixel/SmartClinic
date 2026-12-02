namespace SmartClinic.ViewModels.Appointments;

/// <summary>Model of the shared _DoctorAppointmentsTable partial (used by the dashboard and the full list).</summary>
public class DoctorAppointmentsTableModel
{
    public List<DoctorAppointmentItemViewModel> Items { get; set; } = new();

    /// <summary>After an action, go back to the dashboard (true) or to the full list (false).</summary>
    public bool FromDashboard { get; set; }
}
