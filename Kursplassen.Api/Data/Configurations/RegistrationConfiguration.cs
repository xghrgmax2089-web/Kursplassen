using Kursplassen.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kursplassen.Api.Data.Configurations;

public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.ToTable("registrations");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)");

        builder.Property(r => r.CourseId)
            .HasColumnName("course_id")
            .HasColumnType("char(36)");

        builder.Property(r => r.ParticipantUserId)
            .HasColumnName("participant_user_id")
            .HasColumnType("char(36)");

        builder.Property(r => r.RegisteredAtUtc)
            .HasColumnName("registered_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(r => r.CancelledAtUtc)
            .HasColumnName("cancelled_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(r => r.ActiveParticipantUserId)
            .HasColumnName("active_participant_user_id")
            .HasColumnType("char(36)");

        // Relasjon: ett kurs har mange påmeldinger
        builder.HasOne(r => r.Course)
            .WithMany(c => c.Registrations)
            .HasForeignKey(r => r.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relasjon: én bruker har mange påmeldinger
        builder.HasOne(r => r.Participant)
            .WithMany(u => u.Registrations)
            .HasForeignKey(r => r.ParticipantUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Databasen stopper to aktive påmeldinger for samme deltaker på samme kurs
        builder.HasIndex(r => new { r.CourseId, r.ActiveParticipantUserId })
            .IsUnique()
            .HasDatabaseName("ux_registrations_course_active_participant");
    }
}