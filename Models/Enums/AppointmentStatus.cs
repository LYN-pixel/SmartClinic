namespace SmartClinic.Models.Enums;

/// <summary>
/// Stored in the database as text (e.g. 'Pending'), see AppointmentConfiguration.
/// Allowed transitions are enforced in AppointmentService, not here.
/// </summary>
public enum AppointmentStatus
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2,
    Completed = 3,
    Cancelled = 4
}
