using System.ComponentModel.DataAnnotations;
using Kursplassen.Api.Entities;

namespace Kursplassen.Api.DTOs.Courses;

public class CourseRequest : IValidatableObject
{
    [Required] 
    [StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required] 
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public DateTime? StartsAtUtc { get; set; }
    
    [Required]
    public DateTime? EndsAtUtc { get; set; }

    [Required] [StringLength(180)] public string Location { get; set; } = string.Empty;
    
    [Range(1, 10000)]
    public int Capacity { get; set; }

    public CourseStatus Status { get; set; } = CourseStatus.Draft;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndsAtUtc <= StartsAtUtc)
        {
            yield return new ValidationResult(
                "End time must be after start time.",
                new[] { nameof(EndsAtUtc) });
        }
    }
}