using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Services.Interfaces;

public interface IContactMessageService
{
    // ----- public: the Home page contact form -----
    Task<ServiceResult> SubmitAsync(ContactFormViewModel model);

    // ----- admin: the inbox -----
    Task<PagedResult<ContactMessageItemViewModel>> SearchAsync(string? search, string? status, int page, int pageSize);
    Task<int> CountUnreadAsync();

    /// <summary>Opens one message and marks it as read.</summary>
    Task<ContactMessageItemViewModel?> GetAndMarkReadAsync(int id);

    Task<ServiceResult> DeleteAsync(int id);
}
