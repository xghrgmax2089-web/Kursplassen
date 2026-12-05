using Kursplassen.Api.Entities;

namespace Kursplassen.Api.DTOs.Courses;

public class CourseResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int RegisteredCount { get; set; }
    public int AvailableSeats { get; set; }
    public CourseStatus Status { get; set; }
    public string InstructorName { get; set; } = string.Empty;
}
