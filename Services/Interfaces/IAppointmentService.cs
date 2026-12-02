using SmartClinic.Models.Enums;
using SmartClinic.Services.Common;
using SmartClinic.ViewModels.Appointments;
using SmartClinic.ViewModels.Booking;

namespace SmartClinic.Services.Interfaces;

// The admin screens are added to this interface later.
public interface IAppointmentService
{
    // ----- Booking (patient) -----
    Task<BookingFormViewModel?> GetBookingPreviewAsync(int doctorId, DateOnly date, TimeOnly time);
    Task FillDoctorSummaryAsync(BookingFormViewModel model);
    Task<ServiceResult> BookAsync(int patientUserId, BookingFormViewModel model);

    // ----- Patient: My Appointments + dashboard -----
    Task<PagedResult<PatientAppointmentItemViewModel>> GetPatientAppointmentsAsync(
        int patientUserId, AppointmentStatus? status, int page, int pageSize);

    Task<ServiceResult> CancelByPatientAsync(int patientUserId, int appointmentId);
    Task<PatientDashboardViewModel> GetPatientDashboardAsync(int patientUserId);

    // ----- Doctor: dashboard, list and decisions (the doctor is identified by the logged-in USER id) -----
    Task<DoctorDashboardViewModel> GetDoctorDashboardAsync(int doctorUserId);

    Task<PagedResult<DoctorAppointmentItemViewModel>> GetDoctorAppointmentsAsync(
        int doctorUserId, AppointmentStatus? status, int page, int pageSize);

    Task<ServiceResult> AcceptAsync(int doctorUserId, int appointmentId);
    Task<ServiceResult> RejectAsync(int doctorUserId, int appointmentId);
    Task<ServiceResult> CompleteAsync(int doctorUserId, int appointmentId);
}
