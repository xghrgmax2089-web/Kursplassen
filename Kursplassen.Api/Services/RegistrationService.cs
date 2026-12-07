using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs.Registrations;
using Kursplassen.Api.Entities;
using Kursplassen.Api.Exceptions;
using Kursplassen.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Services;

public class RegistrationService : IRegistrationService
{
    private const int MaxAttempts = 3;
    
    private readonly KursplassenDbContext _db;
    private readonly ILogger<RegistrationService> _logger;
    
    public RegistrationService(KursplassenDbContext db, ILogger<RegistrationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<RegistrationResponse> RegisterAsync(Guid courseId, Guid participantUserId)
    {
        for (var attempt = 1;; attempt++)
        {
            try
            {
                return await TryRegisterAsync(courseId, participantUserId);
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts)
            {
                _logger.LogInformation(
                    "Concurrency conflict on course {CourseId}, retrying (attempt {Attempt})",
                    courseId, attempt);
                _db.ChangeTracker.Clear();
            }
            catch (DbUpdateException ex) when (ex is not DbUpdateConcurrencyException)
            {
                _db.ChangeTracker.Clear();

                if (await HasActiveRegistrationAsync(courseId, participantUserId))
                {
                    throw new ConflictException("You already have an active registration for this course.");
                }

                throw;
            }
        }
    }

    public async Task<IReadOnlyList<RegistrationResponse>> GetMineAsync(Guid participantUserId)
    {
        return await _db.Registrations
            .Where(r => r.ParticipantUserId == participantUserId)
            .OrderBy(r => r.Course.StartsAtUtc)
            .Select(r => new RegistrationResponse
            {
                Id = r.Id,
                CourseId = r.CourseId,
                CourseTitle = r.Course.Title,
                CourseStartsAtUtc = r.Course.StartsAtUtc,
                CourseEndsAtUtc = r.Course.EndsAtUtc,
                CourseLocation = r.Course.Location,
                RegisteredAtUtc = r.RegisteredAtUtc,
                CancelledAtUtc = r.CancelledAtUtc,
                IsActive = r.CancelledAtUtc == null
            })
            .ToListAsync();
    }

    public async Task CancelAsync(Guid registrationId, Guid participantUserId)
    {
        var registration = await _db.Registrations.FirstOrDefaultAsync(r => r.Id == registrationId)
                           ?? throw new NotFoundException("Registration not found.");

        if (registration.ParticipantUserId != participantUserId)
        {
            throw new ForbiddenException("You can only cancel your own registrations.");
        }

        if (registration.CancelledAtUtc is not null)
        {
            throw new ConflictException("Registration is already cancelled.");
        }

        registration.CancelledAtUtc = DateTime.UtcNow;
        registration.ActiveParticipantUserId = null;
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Registration {RegistrationId} cancelled by {UserId}", registrationId, participantUserId);
    }

    private async Task<RegistrationResponse> TryRegisterAsync(Guid courseId, Guid participantUserId)
    {
        var now = DateTime.UtcNow;

        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

        if (course is null || course.Status != CourseStatus.Published)
        {
            throw new NotFoundException("Course not found.");
        }

        if (course.StartsAtUtc <= now)
        {
            throw new ConflictException("Course has already started.");
        }

        if (await HasActiveRegistrationAsync(courseId, participantUserId))
        {
            throw new ConflictException("You already have an active registration for this course.");
        }
        var activeCount = await _db.Registrations
            .CountAsync(r => r.CourseId == courseId && r.CancelledAtUtc == null);

        if (activeCount >= course.Capacity)
        {
            throw new ConflictException("Course is full.");
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            CourseId = courseId,
            ParticipantUserId = participantUserId,
            RegisteredAtUtc = now,
            ActiveParticipantUserId = participantUserId
        };

        _db.Registrations.Add(registration);
        course.UpdatedAtUtc = now;
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "User {UserId} registered for course {CourseId}", participantUserId, courseId);

        return ToResponse(registration, course);
    }

    private Task<bool> HasActiveRegistrationAsync(Guid courseId, Guid participantUserId)
    {
        return _db.Registrations.AnyAsync(r =>
            r.CourseId == courseId &&
            r.ParticipantUserId == participantUserId &&
            r.CancelledAtUtc == null);
    }

    private static RegistrationResponse ToResponse(Registration registration, Course course)
    {
        return new RegistrationResponse
        {
            Id = registration.Id,
            CourseId = course.Id,
            CourseTitle = course.Title,
            CourseStartsAtUtc = course.StartsAtUtc,
            CourseEndsAtUtc = course.EndsAtUtc,
            CourseLocation = course.Location,
            RegisteredAtUtc = registration.RegisteredAtUtc,
            CancelledAtUtc = registration.CancelledAtUtc,
            IsActive = registration.CancelledAtUtc == null
        };
    }
}