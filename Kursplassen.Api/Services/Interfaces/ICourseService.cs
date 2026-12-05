using Kursplassen.Api.DTOs.Courses;

namespace Kursplassen.Api.Services.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<CourseResponse>> GetPublishedUpcomingAsync();
    Task<CourseResponse> GetByIdAsync(Guid courseId, Guid? currentUserId);
    Task<CourseResponse> CreateAsync(CourseRequest request, Guid ownerUserId);
    Task<CourseResponse> UpdateAsync(Guid courseId, CourseRequest request, Guid currentUserId);
    Task DeleteAsync(Guid courseId, Guid currentUserId);
}