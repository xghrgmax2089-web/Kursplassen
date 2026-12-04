using Kursplassen.Api.Entities;

namespace Kursplassen.Api.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}