using Kursplassen.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Data;

public class KursplassenDbContext : DbContext
{
    public KursplassenDbContext(DbContextOptions<KursplassenDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KursplassenDbContext).Assembly);
    }
}