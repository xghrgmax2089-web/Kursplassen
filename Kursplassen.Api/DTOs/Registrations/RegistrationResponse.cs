namespace Kursplassen.Api.DTOs.Registrations;

public class RegistrationResponse
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DateTime CourseStartsAtUtc { get; set; }
    public DateTime CourseEndsAtUtc { get; set; }
    public string CourseLocation { get; set; } = string.Empty;
    public DateTime RegisteredAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public bool IsActive { get; set; }
}