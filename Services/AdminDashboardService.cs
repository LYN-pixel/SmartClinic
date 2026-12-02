using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Admin;

namespace SmartClinic.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly ClinicDbContext _db;

    public AdminDashboardService(ClinicDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardViewModel> GetAsync()
    {
        var year = DateTime.Today.Year;

        // ----- cards: every number is counted from the database -----
        var totalDoctors = await _db.Doctors.CountAsync();
        var totalPatients = await _db.Patients.CountAsync();
        var totalAppointments = await _db.Appointments.CountAsync();
        var specialties = await _db.Specialties.CountAsync();

        // ----- appointments by status (one GROUP BY, used by the cards and the doughnut chart) -----
        var statusCounts = await _db.Appointments
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Total = g.Count() })
            .ToListAsync();

        int CountOf(AppointmentStatus status) => statusCounts.FirstOrDefault(c => c.Status == status)?.Total ?? 0;

        var allStatuses = Enum.GetValues<AppointmentStatus>();

        // ----- appointments by month of the appointment date, current year -----
        var firstDay = new DateOnly(year, 1, 1);
        var lastDay = new DateOnly(year, 12, 31);

        var monthly = await _db.Appointments
            .Where(a => a.AppointmentDate >= firstDay && a.AppointmentDate <= lastDay)
            .GroupBy(a => a.AppointmentDate.Month)
            .Select(g => new { Month = g.Key, Total = g.Count() })
            .ToListAsync();

        // always 12 values, 0 for months without appointments
        var byMonth = Enumerable.Range(1, 12)
            .Select(m => monthly.FirstOrDefault(x => x.Month == m)?.Total ?? 0)
            .ToList();

        // ----- appointments per doctor, highest first (top 8) -----
        var perDoctor = await _db.Appointments
            .GroupBy(a => a.Doctor.User.FullName)
            .Select(g => new { Doctor = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .Take(8)
            .ToListAsync();

        // ----- latest appointments (by the time they were booked) -----
        var latest = await _db.Appointments
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(8)
            .Select(a => new AdminAppointmentItemViewModel
            {
                Id = a.Id,
                PatientName = a.Patient.User.FullName,
                DoctorName = a.Doctor.User.FullName,
                SpecialtyName = a.Doctor.Specialty.Name,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return new AdminDashboardViewModel
        {
            TotalDoctors = totalDoctors,
            TotalPatients = totalPatients,
            TotalAppointments = totalAppointments,
            PendingCount = CountOf(AppointmentStatus.Pending),
            AcceptedCount = CountOf(AppointmentStatus.Accepted),
            CompletedCount = CountOf(AppointmentStatus.Completed),
            CancelledCount = CountOf(AppointmentStatus.Cancelled),
            SpecialtiesCount = specialties,

            Year = year,
            AppointmentsByMonth = byMonth,

            StatusLabels = allStatuses.Select(s => s.ToString()).ToList(),
            StatusValues = allStatuses.Select(CountOf).ToList(),

            DoctorLabels = perDoctor.Select(x => x.Doctor).ToList(),
            DoctorValues = perDoctor.Select(x => x.Total).ToList(),

            Latest = latest
        };
    }
}
