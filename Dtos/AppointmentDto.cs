using System.Text.Json.Serialization;
using SmartClinic.Models.Enums;

namespace SmartClinic.Dtos;

public class AppointmentDto
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>Written as 2026-10-27</summary>
    public DateOnly Date { get; set; }

    /// <summary>Written as 09:30:00</summary>
    public TimeOnly Time { get; set; }

    /// <summary>Written as text (Pending, Accepted, ...), not as a number.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AppointmentStatus Status { get; set; }
}
