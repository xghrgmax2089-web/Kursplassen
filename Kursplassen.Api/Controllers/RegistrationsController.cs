using Kursplassen.Api.DTOs.Registrations;
using Kursplassen.Api.Entities;
using Kursplassen.Api.Extensions;
using Kursplassen.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Participant))]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;  
    }

    [HttpPost("api/courses/{courseId:guid}/registrations")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistrationResponse>> Register(Guid courseId)
    {
        var registration = await _registrationService.RegisterAsync(courseId, User.GetUserId());
        return StatusCode(StatusCodes.Status201Created, registration);
    }

    [HttpGet("api/registrations/mine")]
    public async Task<ActionResult<IReadOnlyList<RegistrationResponse>>> GetMine()
    {
        return Ok(await _registrationService.GetMineAsync(User.GetUserId()));
    }

    [HttpDelete("api/registrations/{registrationId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid registrationId)
    {
        await _registrationService.CancelAsync(registrationId, User.GetUserId());
        return NoContent();
    }
}