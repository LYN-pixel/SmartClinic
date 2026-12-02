using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Profiles;

namespace SmartClinic.Services.Interfaces;

/// <summary>
/// Every method takes the logged-in USER id. The profile to read or change is never chosen by the browser,
/// so nobody can open or edit another person's profile by changing an id.
/// </summary>
public interface IProfileService
{
    // ----- doctor -----
    Task<DoctorProfileFormViewModel?> GetDoctorAsync(int userId);
    Task FillDoctorReadOnlyAsync(int userId, DoctorProfileFormViewModel model);
    Task<ServiceResult> UpdateDoctorAsync(int userId, DoctorProfileFormViewModel model);

    // ----- patient -----
    Task<PatientProfileFormViewModel?> GetPatientAsync(int userId);
    Task FillPatientReadOnlyAsync(int userId, PatientProfileFormViewModel model);
    Task<ServiceResult> UpdatePatientAsync(int userId, PatientProfileFormViewModel model);

    // ----- admin -----
    Task<AdminProfileFormViewModel?> GetAdminAsync(int userId);
    Task<ServiceResult> UpdateAdminAsync(int userId, AdminProfileFormViewModel model);
}
