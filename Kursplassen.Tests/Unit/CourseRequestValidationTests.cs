using System.ComponentModel.DataAnnotations;
using Kursplassen.Api.DTOs.Courses;

namespace Kursplassen.Tests.Unit;

public class CourseRequestValidationTests
{
    [Fact]
    public void Validate_EndBeforeStart_ReturnsError()
    {
        var request = CreateRequest(
            startsAtUtc: new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc),
            endsAtUtc: new DateTime(2027, 1, 15, 9, 0, 0, DateTimeKind.Utc));

        var results = request.Validate(new ValidationContext(request)).ToList();

        var error = Assert.Single(results);
        Assert.Contains(nameof(CourseRequest.EndsAtUtc), error.MemberNames);
    }

    [Fact]
    public void Validate_EndAfterStart_ReturnsNoErrors()
    {
        var request = CreateRequest(
            startsAtUtc: new DateTime(2027, 1, 15, 9, 0, 0, DateTimeKind.Utc),
            endsAtUtc: new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc));

        var results = request.Validate(new ValidationContext(request)).ToList();

        Assert.Empty(results);
    }

    private static CourseRequest CreateRequest(DateTime startsAtUtc, DateTime endsAtUtc)
    {
        return new CourseRequest
        {
            Title = "Test course",
            Description = "A course for testing.",
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = endsAtUtc,
            Location = "Online",
            Capacity = 5
        };
    }
}