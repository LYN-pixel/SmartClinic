using Microsoft.AspNetCore.Mvc;
using SmartClinic.Dtos;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Controllers.Api;

/// <summary>Public: the active doctors.</summary>
[ApiController]
[IgnoreAntiforgeryToken]
[Route("api/doctors")]
public class DoctorsApiController : ControllerBase
{
    private readonly IApiDataService _data;

    public DoctorsApiController(IApiDataService data)
    {
        _data = data;
    }

    /// <summary>All active doctors. Optional filters: name (partial), specialtyId, specialty (partial name).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DoctorDto>>> GetAll(
        [FromQuery] string? name, [FromQuery] int? specialtyId, [FromQuery] string? specialty)
    {
        var doctors = await _data.GetDoctorsAsync(name, specialtyId, specialty);
        return Ok(doctors);
    }

    /// <summary>One doctor's details. 404 when the id does not exist (or the doctor is not active).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DoctorDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDetailsDto>> GetById(int id)
    {
        var doctor = await _data.GetDoctorAsync(id);
        if (doctor is null)
            return NotFound(new ProblemDetails { Title = "Doctor not found", Status = StatusCodes.Status404NotFound });

        return Ok(doctor);
    }
}
