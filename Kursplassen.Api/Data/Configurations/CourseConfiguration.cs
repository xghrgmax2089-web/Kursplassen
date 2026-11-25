using Kursplassen.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kursplassen.Api.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)");

        builder.Property(c => c.OwnerUserId)
            .HasColumnName("owner_user_id")
            .HasColumnType("char(36)");

        builder.Property(c => c.Title)
            .HasColumnName("title")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(c => c.StartsAtUtc)
            .HasColumnName("starts_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(c => c.EndsAtUtc)
            .HasColumnName("ends_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(c => c.Location)
            .HasColumnName("location")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(c => c.Capacity)
            .HasColumnName("capacity")
            .HasColumnType("int unsigned");

        builder.Property(c => c.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasColumnType("enum('Draft','Published','Cancelled')")
            .IsRequired();

        builder.Property(c => c.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(c => c.UpdatedAtUtc)
            .HasColumnName("updated_at_utc")
            .HasColumnType("datetime(6)");

        // Relasjon: en instruktør eier mange kurs
        builder.HasOne(c => c.Owner)
            .WithMany(u => u.OwnedCourses)
            .HasForeignKey(c => c.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}