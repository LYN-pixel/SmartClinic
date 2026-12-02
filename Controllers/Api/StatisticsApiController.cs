using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Dtos;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Controllers.Api;

/// <summary>Admin only: the numbers behind the dashboard charts (optional endpoint).</summary>
[ApiController]
[IgnoreAntiforgeryToken]
[Authorize(Roles = RoleNames.Admin)]
[Route("api/statistics")]
public class StatisticsApiController : ControllerBase
{
    private readonly IApiDataService _data;

    public StatisticsApiController(IApiDataService data)
    {
        _data = data;
    }

    [HttpGet]
    [ProducesResponseType(typeof(StatisticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<StatisticsDto>> Get()
    {
        var statistics = await _data.GetStatisticsAsync();
        return Ok(statistics);
    }
}
