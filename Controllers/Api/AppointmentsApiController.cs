using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Dtos;
using SmartClinic.Models;
using SmartClinic.Models.Enums;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Controllers.Api;

/// <summary>
/// Admin only. Not logged in: 401. Logged in as another role: 403.
/// (The cookie events in Program.cs return these codes for /api paths instead of redirecting to a page.)
/// </summary>
[ApiController]
[IgnoreAntiforgeryToken]
[Authorize(Roles = RoleNames.Admin)]
[Route("api/appointments")]
public class AppointmentsApiController : ControllerBase
{
    private const int MaxPageSize = 100;

    private readonly IApiDataService _data;

    public AppointmentsApiController(IApiDataService data)
    {
        _data = data;
    }

    /// <summary>
    /// Appointments with patient name, doctor name, date, time and status, newest first.
    /// Optional filters: status, from, to (dates as yyyy-MM-dd). Paging: page, pageSize (max 100).
    /// The total number of matches is returned in the X-Total-Count header.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<AppointmentDto>>> GetAll(
        [FromQuery] AppointmentStatus? status,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        // A wrong status or a badly written date is already rejected with 400 by [ApiController].
        // These are the rules it cannot know:
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid date range",
                Detail = "'from' must not be later than 'to'.",
                Status = StatusCodes.Status400BadRequest
            });

        if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid paging",
                Detail = $"'page' must be 1 or more and 'pageSize' must be between 1 and {MaxPageSize}.",
                Status = StatusCodes.Status400BadRequest
            });

        var (items, total) = await _data.GetAppointmentsAsync(status, from, to, page, pageSize);

        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items);
    }
}
