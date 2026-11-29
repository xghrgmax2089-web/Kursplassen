using Kursplassen.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Data;

public static class SeedData
{
    public const string TestPassword = "passord123!";

    public static async Task SeedAsync(KursplassenDbContext db)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        var hasher = new PasswordHasher<User>();
        var now = DateTime.UtcNow;
        
        var Ryan = CreateUser("Ryan Smith", "Ryry@hotmail.com", UserRole.Instructor);
        var Hedda = CreateUser("Hedda Gjerdmund", "HeddaEple@hotmail.com", UserRole.Instructor);
        var Mariona = CreateUser("Mariona Sanchez", "Guac@hotmail.com", UserRole.Participant);
        var Leon = CreateUser("Leon Asutrias", "Leon123@hotmail.com", UserRole.Participant);
        var William = CreateUser("William Strandberg", "willi@hotmail.com", UserRole.Participant);
        var Sasha = CreateUser("Sasha Wronski", "Sashaaa@hotmail.com", UserRole.Participant);

        db.Users.AddRange(Ryan, Hedda, Mariona, Leon, William, Sasha);
        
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

    }
}