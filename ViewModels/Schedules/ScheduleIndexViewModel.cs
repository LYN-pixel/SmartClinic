using SmartClinic.Services.Common;

namespace SmartClinic.ViewModels.Schedules;

public class ScheduleIndexViewModel
{
    /// <summary>Optional: show only this date.</summary>
    public DateTime? FilterDate { get; set; }

    /// <summary>"upcoming" (default), "past" or "all". Ignored when FilterDate is set.</summary>
    public string Scope { get; set; } = "upcoming";

    public PagedResult<ScheduleListItemViewModel> Result { get; set; } = new();
}
