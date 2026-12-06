using Kursplassen.Api.DTOs.Registrations;

namespace Kursplassen.Api.Services.Interfaces;

public interface IRegistrationService
{
    Task<RegistrationResponse> RegisterAsync(Guid courseId, Guid participantUserId);
    Task<IReadOnlyList<RegistrationResponse>> GetMineAsync(Guid participantUserId);
    Task CancelAsync(Guid registrationId, Guid participantUserId);
}