using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Account;

namespace SmartClinic.Services.Interfaces;

public interface IAuthService
{
    Task<ServiceResult> RegisterPatientAsync(RegisterViewModel model);
    Task<LoginResult> LoginAsync(string email, string password);
    Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model);

    /// <summary>Used on every request to kick out users who were deactivated or deleted.</summary>
    Task<bool> IsUserActiveAsync(int userId);
}
