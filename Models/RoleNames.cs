namespace SmartClinic.Models;

/// <summary>
/// Single source of truth for role names and ids.
/// Use in attributes: [Authorize(Roles = RoleNames.Admin)]
/// </summary>
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Patient = "Patient";

    public const int AdminId = 1;
    public const int DoctorId = 2;
    public const int PatientId = 3;
}
