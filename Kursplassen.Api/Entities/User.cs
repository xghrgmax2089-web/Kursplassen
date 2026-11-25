namespace Kursplassen.Api.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<Course> OwnedCourses { get; set; } = new List<Course>();
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}