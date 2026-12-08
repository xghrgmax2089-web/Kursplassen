using Kursplassen.Api.Data;
using Kursplassen.Api.Entities;
using Kursplassen.Api.Exceptions;
using Kursplassen.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Kursplassen.Tests.Unit;

public class RegistrationServiceTests
{
    [Fact]
    public async Task RegisterAsync_CourseIsFull_ThrowsConflictException()
    {
        await using var db = TestDb.Create();
        var course = await SeedCourseAsync(db, capacity: 1);
        var firstParticipant = await SeedParticipantAsync(db, "first@example.com");
        var secondParticipant = await SeedParticipantAsync(db, "second@example.com");
        var service = new RegistrationService(db, NullLogger<RegistrationService>.Instance);

        await service.RegisterAsync(course.Id, firstParticipant.Id);

        var exception =
            await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(course.Id, secondParticipant.Id));
        Assert.Equal("Course is full.", exception.Message);
    }

    [Fact]
    public async Task RegisterAsync_AlreadyRegistered_ThrowsConflictException()
    {
        await using var db = TestDb.Create();
        var course = await SeedCourseAsync(db, capacity: 10);
        var participant = await SeedParticipantAsync(db, "nora@example.com");
        var service = new RegistrationService(db, NullLogger<RegistrationService>.Instance);

        await service.RegisterAsync(course.Id, participant.Id);

        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(course.Id, participant.Id));
    }

    private static async Task<Course> SeedCourseAsync(KursplassenDbContext db, uint capacity)
    {
        var instructor = await SeedUserAsync(db, "instructor@example.com", UserRole.Instructor);
        var now = DateTime.UtcNow;
        
        var course = new Course
        {
            Id = Guid.NewGuid(),
            OwnerUserId = instructor.Id,
            Title = "Test course",
            Description = "A course for testing.",
            StartsAtUtc = now.AddDays(7),
            EndsAtUtc = now.AddDays(7).AddHours(3),
            Location = "Online",
            Capacity = capacity,
            Status = CourseStatus.Published,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return course;
    }

    private static Task<User> SeedParticipantAsync(KursplassenDbContext db, string email)
    {
        return SeedUserAsync(db, email, UserRole.Participant);
    }

    private static async Task<User> SeedUserAsync(KursplassenDbContext db, string email, UserRole role)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            DisplayName = email,
            PasswordHash = "not-used-in-this-test",
            Role = role,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
}