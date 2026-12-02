using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Services.Interfaces;

public interface IAdminDashboardService
{
    Task<AdminDashboardViewModel> GetAsync();
}
