namespace SmartClinic.Dtos;

/// <summary>The numbers behind the admin dashboard charts.</summary>
public class StatisticsDto
{
    public int TotalDoctors { get; set; }
    public int TotalPatients { get; set; }
    public int TotalAppointments { get; set; }
    public int TotalSpecialties { get; set; }

    public int Year { get; set; }

    /// <summary>Appointments per status, e.g. { "Pending": 5, "Accepted": 8, ... }</summary>
    public Dictionary<string, int> AppointmentsByStatus { get; set; } = new();

    /// <summary>12 items (January to December) for the current year.</summary>
    public List<MonthCountDto> AppointmentsByMonth { get; set; } = new();
}

public class MonthCountDto
{
    public int Month { get; set; }
    public int Total { get; set; }
}
