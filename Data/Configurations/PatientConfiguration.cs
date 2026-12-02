using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;
using SmartClinic.Models.Enums;

namespace SmartClinic.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.ImagePath).HasMaxLength(260);

        // Stored as readable text ('Male' / 'Female')
        builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(10).IsRequired();

        // DateOnly -> SQL "date" type (not a string)
        builder.Property(p => p.DateOfBirth).HasColumnType("date");

        builder.HasOne(p => p.User)
               .WithOne(u => u.PatientProfile)
               .HasForeignKey<Patient>(p => p.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        // ---------- Seed data ----------
        // Patient ids 1-8 use user ids 8-15 (the last patient is inactive).
        builder.HasData(
            new Patient { Id = 1, UserId = 8,  DateOfBirth = new DateOnly(1991, 4, 12),  Gender = Gender.Female },
            new Patient { Id = 2, UserId = 9,  DateOfBirth = new DateOnly(1985, 9, 3),   Gender = Gender.Male },
            new Patient { Id = 3, UserId = 10, DateOfBirth = new DateOnly(1998, 1, 25),  Gender = Gender.Female },
            new Patient { Id = 4, UserId = 11, DateOfBirth = new DateOnly(1979, 11, 30), Gender = Gender.Male },
            new Patient { Id = 5, UserId = 12, DateOfBirth = new DateOnly(2001, 6, 8),   Gender = Gender.Female },
            new Patient { Id = 6, UserId = 13, DateOfBirth = new DateOnly(1993, 2, 17),  Gender = Gender.Male },
            new Patient { Id = 7, UserId = 14, DateOfBirth = new DateOnly(1988, 7, 21),  Gender = Gender.Female },
            new Patient { Id = 8, UserId = 15, DateOfBirth = new DateOnly(1990, 5, 2),   Gender = Gender.Male });
    }
}
