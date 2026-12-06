using Kursplassen.Api.DTOs.Courses;
using Kursplassen.Api.Entities;
using Kursplassen.Api.Extensions;
using Kursplassen.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetAll()
    {
        return Ok(await _courseService.GetPublishedUpcomingAsync());
    }

    [HttpGet("{courseId:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponse>> GetById(Guid courseId)
    {
        return Ok(await _courseService.GetByIdAsync(courseId, User.TryGetUserId()));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Instructor))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CourseResponse>> Create(CourseRequest request)
    {
        var course = await _courseService.CreateAsync(request, User.GetUserId());
        return CreatedAtAction(nameof(GetById), new { courseId = course.Id }, course);
    }

    [HttpPut("{courseId:guid}")]
    [Authorize(Roles = nameof(UserRole.Instructor))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseResponse>> Update(Guid courseId, CourseRequest request)
    {
        return Ok(await _courseService.UpdateAsync(courseId, request, User.GetUserId()));
    }

    [HttpDelete("{courseId:guid}")]
    [Authorize(Roles = nameof(UserRole.Instructor))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid courseId)
    {
        await _courseService.DeleteAsync(courseId, User.GetUserId());
        return NoContent();
    }
}