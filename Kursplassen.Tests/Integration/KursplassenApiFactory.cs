using Kursplassen.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Tests.Integration;

public class KursplassenApiFactory : WebApplicationFactory<Program>
{
    private const string TestConnectionString =
        "Server=localhost;Port=3306;Database=kursplassen_test;User=kursplassen_app;Password=Kursplassen_dev_123;";

    public KursplassenApiFactory()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", TestConnectionString);

        var options = new DbContextOptionsBuilder<KursplassenDbContext>()
            .UseMySQL(TestConnectionString)
            .Options;

        using var db = new KursplassenDbContext(options);
        db.Database.EnsureDeleted();
    }
}