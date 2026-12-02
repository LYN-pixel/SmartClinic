using Microsoft.AspNetCore.Mvc;
using SmartClinic.Dtos;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Controllers.Api;

/// <summary>Public: the specialties with their number of active doctors.</summary>
[ApiController]
[IgnoreAntiforgeryToken]
[Route("api/specialties")]
public class SpecialtiesApiController : ControllerBase
{
    private readonly IApiDataService _data;

    public SpecialtiesApiController(IApiDataService data)
    {
        _data = data;
    }

    /// <summary>All specialties with a doctor count.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<SpecialtyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SpecialtyDto>>> GetAll()
    {
        var specialties = await _data.GetSpecialtiesAsync();
        return Ok(specialties);
    }
}
