using Kursplassen.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Data;

public static class SeedData
{
    public const string TestPassword = "Passord123!";

    public static async Task SeedAsync(KursplassenDbContext db)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        var hasher = new PasswordHasher<User>();
        var now = DateTime.UtcNow;

        var ida = CreateUser("Ida Hansen", "ida@example.com", UserRole.Instructor);
        var omar = CreateUser("Omar Ali", "omar@example.com", UserRole.Instructor);
        var nora = CreateUser("Nora Berg", "nora@example.com", UserRole.Participant);
        var emil = CreateUser("Emil Olsen", "emil@example.com", UserRole.Participant);
        var sara = CreateUser("Sara Nilsen", "sara@example.com", UserRole.Participant);
        var jonas = CreateUser("Jonas Lund", "jonas@example.com", UserRole.Participant);

        db.Users.AddRange(ida, omar, nora, emil, sara, jonas);

        var today = now.Date;

        var python = CreateCourse(ida, "Grunnleggende Python",
            "Introduksjon til programmering med Python.",
            today.AddDays(14).AddHours(9), today.AddDays(14).AddHours(14),
            "Sandefjord, rom A", 12, CourseStatus.Published);

        var sql = CreateCourse(omar, "Introduksjon til SQL",
            "Grunnleggende spørringer og databaser.",
            today.AddDays(15).AddHours(9), today.AddDays(15).AddHours(12),
            "Nettbasert", 2, CourseStatus.Published);

        var restApi = CreateCourse(ida, "REST API med ASP.NET Core",
            "Bygg et REST API med controllere og EF Core.",
            today.AddDays(16).AddHours(9), today.AddDays(16).AddHours(15),
            "Sandefjord, rom B", 10, CourseStatus.Draft);

        var git = CreateCourse(omar, "Git og GitHub",
            "Versjonskontroll for utviklere.",
            today.AddDays(17).AddHours(9), today.AddDays(17).AddHours(12),
            "Nettbasert", 8, CourseStatus.Cancelled);

        var docker = CreateCourse(omar, "Docker for utviklere",
            "Containere for utvikling og drift.",
            today.AddDays(-20).AddHours(9), today.AddDays(-20).AddHours(14),
            "Sandefjord, rom A", 10, CourseStatus.Published);

        var security = CreateCourse(ida, "Sikkerhet i webapplikasjoner",
            "Vanlige sårbarheter og hvordan du unngår dem.",
            today.AddDays(20).AddHours(9), today.AddDays(20).AddHours(13),
            "Nettbasert", 6, CourseStatus.Published);

        db.Courses.AddRange(python, sql, restApi, git, docker, security);

        db.Registrations.AddRange(
            CreateRegistration(python, nora),
            CreateRegistration(python, emil),
            CreateRegistration(sql, nora),
            CreateRegistration(sql, sara),
            CreateRegistration(security, jonas, cancelled: true));

        await db.SaveChangesAsync();

        User CreateUser(string displayName, string email, UserRole role)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                DisplayName = displayName,
                Role = role,
                CreatedAtUtc = now
            };
            user.PasswordHash = hasher.HashPassword(user, TestPassword);
            return user;
        }

        Course CreateCourse(User owner, string title, string description,
            DateTime startsAtUtc, DateTime endsAtUtc, string location,
            uint capacity, CourseStatus status)
        {
            return new Course
            {
                Id = Guid.NewGuid(),
                Owner = owner,
                Title = title,
                Description = description,
                StartsAtUtc = startsAtUtc,
                EndsAtUtc = endsAtUtc,
                Location = location,
                Capacity = capacity,
                Status = status,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };
        }

        Registration CreateRegistration(Course course, User participant, bool cancelled = false)
        {
            return new Registration
            {
                Id = Guid.NewGuid(),
                Course = course,
                Participant = participant,
                RegisteredAtUtc = now,
                CancelledAtUtc = cancelled ? now : null,
                ActiveParticipantUserId = cancelled ? null : participant.Id
            };
        }
    }
}