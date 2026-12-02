using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Dtos;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Services;

public class ApiDataService : IApiDataService
{
    private readonly ClinicDbContext _db;
    private readonly IAdminDashboardService _dashboard;

    public ApiDataService(ClinicDbContext db, IAdminDashboardService dashboard)
    {
        _db = db;
        _dashboard = dashboard;
    }

    public async Task<List<DoctorDto>> GetDoctorsAsync(string? name, int? specialtyId, string? specialty)
    {
        // Only ACTIVE doctors are public
        var query = _db.Doctors.AsNoTracking().Where(d => d.User.IsActive);

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim();
            query = query.Where(d => d.User.FullName.Contains(term));
        }

        if (specialtyId.HasValue)
            query = query.Where(d => d.SpecialtyId == specialtyId.Value);

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            var term = specialty.Trim();
            query = query.Where(d => d.Specialty.Name.Contains(term));
        }

        return await query
            .OrderBy(d => d.User.FullName)
            .Select(d => new DoctorDto
            {
                Id = d.Id,
                Name = d.User.FullName,
                Specialty = d.Specialty.Name,
                YearsOfExperience = d.YearsOfExperience,
                ImagePath = d.ImagePath
            })
            .ToListAsync();
    }

    public async Task<DoctorDetailsDto?> GetDoctorAsync(int id) =>
        await _db.Doctors
            .AsNoTracking()
            .Where(d => d.Id == id && d.User.IsActive)
            .Select(d => new DoctorDetailsDto
            {
                Id = d.Id,
                Name = d.User.FullName,
                Specialty = d.Specialty.Name,
                YearsOfExperience = d.YearsOfExperience,
                Biography = d.Biography,
                ConsultationInfo = d.ConsultationInfo,
                ImagePath = d.ImagePath
            })
            .FirstOrDefaultAsync();

    public async Task<List<SpecialtyDto>> GetSpecialtiesAsync() =>
        await _db.Specialties
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SpecialtyDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IsActive = s.IsActive,
                DoctorCount = s.Doctors.Count(d => d.User.IsActive)    // counted in SQL
            })
            .ToListAsync();

    public async Task<(List<AppointmentDto> Items, int Total)> GetAppointmentsAsync(
        AppointmentStatus? status, DateOnly? from, DateOnly? to, int page, int pageSize)
    {
        var query = _db.Appointments.AsNoTracking().AsQueryable();

        if (status.HasValue)
        {
            var wanted = status.Value;
            query = query.Where(a => a.Status == wanted);
        }

        if (from.HasValue)
        {
            var first = from.Value;
            query = query.Where(a => a.AppointmentDate >= first);
        }

        if (to.HasValue)
        {
            var last = to.Value;
            query = query.Where(a => a.AppointmentDate <= last);
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.AppointmentDate).ThenByDescending(a => a.AppointmentTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentDto
            {
                Id = a.Id,
                PatientName = a.Patient.User.FullName,
                DoctorName = a.Doctor.User.FullName,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                Status = a.Status
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<StatisticsDto> GetStatisticsAsync()
    {
        // The dashboard service already produces these numbers with database queries: reuse it
        var data = await _dashboard.GetAsync();

        return new StatisticsDto
        {
            TotalDoctors = data.TotalDoctors,
            TotalPatients = data.TotalPatients,
            TotalAppointments = data.TotalAppointments,
            TotalSpecialties = data.SpecialtiesCount,
            Year = data.Year,
            AppointmentsByStatus = data.StatusLabels
                .Zip(data.StatusValues, (label, value) => new { label, value })
                .ToDictionary(x => x.label, x => x.value),
            AppointmentsByMonth = data.AppointmentsByMonth
                .Select((total, index) => new MonthCountDto { Month = index + 1, Total = total })
                .ToList()
        };
    }
}
