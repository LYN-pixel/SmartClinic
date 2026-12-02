using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).HasMaxLength(30).IsRequired();
        builder.HasIndex(r => r.Name).IsUnique();

        // Static reference data: ids are fixed so code can rely on RoleNames.*Id
        builder.HasData(
            new Role { Id = RoleNames.AdminId, Name = RoleNames.Admin },
            new Role { Id = RoleNames.DoctorId, Name = RoleNames.Doctor },
            new Role { Id = RoleNames.PatientId, Name = RoleNames.Patient });
    }
}
