using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Content;

public class ContactMessageIndexViewModel
{
    public string? Search { get; set; }

    /// <summary>"unread", "read" or empty (all).</summary>
    public string? Status { get; set; }

    public int UnreadCount { get; set; }
    public PagedResult<ContactMessageItemViewModel> Result { get; set; } = new();
}
