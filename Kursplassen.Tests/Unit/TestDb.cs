using Kursplassen.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Tests.Unit;

public static class TestDb
{
    public static KursplassenDbContext Create(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<KursplassenDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return new KursplassenDbContext(options);
    }
}