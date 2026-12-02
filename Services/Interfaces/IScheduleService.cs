using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Schedules;

namespace SmartClinic.Services.Interfaces;

public interface IScheduleService
{
    // ----- Doctor screens (the doctor is identified by the logged-in USER id, never by a form field) -----
    Task<PagedResult<ScheduleListItemViewModel>> GetMySchedulesAsync(
        int doctorUserId, DateOnly? date, string? scope, int page, int pageSize);

    Task<ScheduleFormViewModel?> GetForEditAsync(int doctorUserId, int scheduleId);
    Task<ServiceResult> AddAsync(int doctorUserId, ScheduleFormViewModel model);
    Task<ServiceResult> UpdateAsync(int doctorUserId, ScheduleFormViewModel model);
    Task<ServiceResult> DeleteAsync(int doctorUserId, int scheduleId);

    // ----- Used later by the public doctor profile and the booking flow -----

    /// <summary>Free bookable times of one doctor on one date (published, not taken, not in the past).</summary>
    Task<List<TimeOnly>> GetFreeSlotsAsync(int doctorId, DateOnly date);

    /// <summary>Dates (today and later) on which the doctor still has at least one free slot.</summary>
    Task<List<DateOnly>> GetAvailableDatesAsync(int doctorId, int daysAhead = 60);
}
