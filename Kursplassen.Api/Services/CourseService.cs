using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs.Courses;
using Kursplassen.Api.Entities;
using Kursplassen.Api.Exceptions;
using Kursplassen.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Services;

public class CourseService : ICourseService
{
    private readonly KursplassenDbContext _db;
    private readonly ILogger<CourseService> _logger;

    public CourseService(KursplassenDbContext db, ILogger<CourseService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CourseResponse>> GetPublishedUpcomingAsync()
    {
        var now = DateTime.UtcNow;

        var rows = await _db.Courses
            .Where(c => c.Status == CourseStatus.Published && c.StartsAtUtc > now)
            .OrderBy(c => c.StartsAtUtc)
            .Select(c => new
            {
                Course = c,
                InstructorName = c.Owner.DisplayName,
                ActiveCount = c.Registrations.Count(r => r.CancelledAtUtc == null)
            })
            .ToListAsync();

        return rows
            .Select(r => ToResponse(r.Course, r.InstructorName, r.ActiveCount))
            .ToList();
    }

    public async Task<CourseResponse> GetByIdAsync(Guid courseId, Guid? currentUserId)
    {
        var row = await _db.Courses
            .Where(c => c.Id == courseId)
            .Select(c => new
            {
                Course = c,
                InstructorName = c.Owner.DisplayName,
                ActiveCount = c.Registrations.Count(r => r.CancelledAtUtc == null)
            })
            .FirstOrDefaultAsync();

        var isOwner = row is not null && row.Course.OwnerUserId == currentUserId;

        if (row is null || (row.Course.Status != CourseStatus.Published && !isOwner))
        {
            throw new NotFoundException("Course not found.");
        }

        return ToResponse(row.Course, row.InstructorName, row.ActiveCount);
    }

    public async Task<CourseResponse> CreateAsync(CourseRequest request, Guid ownerUserId)
    {
        var now = DateTime.UtcNow;

        var course = new Course
        {
            Id = Guid.NewGuid(),
            OwnerUserId = ownerUserId,
            CreatedAtUtc = now
        };
        ApplyRequest(course, request, now);

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Course {CourseId} created by {UserId}", course.Id, ownerUserId);
        return await GetByIdAsync(course.Id, ownerUserId);
    }

    public async Task<CourseResponse> UpdateAsync(Guid courseId, CourseRequest request, Guid currentUserId)
    {
        var course = await GetOwnedCourseAsync(courseId, currentUserId);

        var activeCount = await _db.Registrations
            .CountAsync(r => r.CourseId == courseId && r.CancelledAtUtc == null);

        if (request.Capacity < activeCount)
        {
            throw new ConflictException(
                $"Capacity cannot be lower than the number of active registrations ({activeCount}).");
        }

        ApplyRequest(course, request, DateTime.UtcNow);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Course {CourseId} updated by {UserId}", courseId, currentUserId);
        return await GetByIdAsync(courseId, currentUserId);
    }

    public async Task DeleteAsync(Guid courseId, Guid currentUserId)
    {
        var course = await GetOwnedCourseAsync(courseId, currentUserId);

        var hasActiveRegistrations = await _db.Registrations
            .AnyAsync(r => r.CourseId == courseId && r.CancelledAtUtc == null);

        if (hasActiveRegistrations)
        {
            throw new ConflictException("Course with active registrations cannot be deleted.");
        }

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Course {CourseId} deleted by {UserId}", courseId, currentUserId);
    }

    private async Task<Course> GetOwnedCourseAsync(Guid courseId, Guid currentUserId)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new NotFoundException("Course not found.");

        if (course.OwnerUserId != currentUserId)
        {
            throw new ForbiddenException("You can only change courses you own.");
        }

        return course;
    }

    private static void ApplyRequest(Course course, CourseRequest request, DateTime now)
    {
        course.Title = request.Title.Trim();
        course.Description = request.Description.Trim();
        course.StartsAtUtc = AsUtc(request.StartsAtUtc!.Value);
        course.EndsAtUtc = AsUtc(request.EndsAtUtc!.Value);
        course.Location = request.Location.Trim();
        course.Capacity = (uint)request.Capacity;
        course.Status = request.Status;
        course.UpdatedAtUtc = now;
    }

    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Local => value.ToUniversalTime(),
        DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        _ => value
    };

    private static CourseResponse ToResponse(Course course, string instructorName, int activeCount)
    {
        var capacity = (int)course.Capacity;

        return new CourseResponse
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartsAtUtc = course.StartsAtUtc,
            EndsAtUtc = course.EndsAtUtc,
            Location = course.Location,
            Capacity = capacity,
            RegisteredCount = activeCount,
            AvailableSeats = Math.Max(0, capacity - activeCount),
            Status = course.Status,
            InstructorName = instructorName
        };
    }
}