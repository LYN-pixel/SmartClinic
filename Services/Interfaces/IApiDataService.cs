using SmartClinic.Dtos;
using SmartClinic.Models.Enums;

namespace SmartClinic.Services.Interfaces;

/// <summary>Reads data for the API controllers and returns DTOs only.</summary>
public interface IApiDataService
{
    Task<List<DoctorDto>> GetDoctorsAsync(string? name, int? specialtyId, string? specialty);
    Task<DoctorDetailsDto?> GetDoctorAsync(int id);
    Task<List<SpecialtyDto>> GetSpecialtiesAsync();

    Task<(List<AppointmentDto> Items, int Total)> GetAppointmentsAsync(
        AppointmentStatus? status, DateOnly? from, DateOnly? to, int page, int pageSize);

    Task<StatisticsDto> GetStatisticsAsync();
}
