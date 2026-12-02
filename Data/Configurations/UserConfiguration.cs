using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    // Password hashes made with ASP.NET Core's PasswordHasher (Identity V3 format).
    // HasData needs fixed values, so every user of a role shares one hash:
    //   Admin   -> Admin@123
    //   Doctors -> Doctor@123
    //   Patients-> Patient@123
    private const string AdminHash   = "AQAAAAEAAYagAAAAEK5H4eiYVlFJPwk0LPc5LscN5Jgy7TAwhtAR63viqvImfqIcwhIhndplak1CTQjnQg==";
    private const string DoctorHash  = "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==";
    private const string PatientHash = "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(200).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
        builder.Property(u => u.Phone).HasMaxLength(20).IsRequired();

        // Unique login (the service should trim and lower-case emails before saving)
        builder.HasIndex(u => u.Email).IsUnique();

        // Real foreign key to Roles; a role cannot be deleted while users use it
        builder.HasOne(u => u.Role)
               .WithMany(r => r.Users)
               .HasForeignKey(u => u.RoleId)
               .OnDelete(DeleteBehavior.Restrict);

        // ---------- Seed data ----------
        // Ids: 1 = admin, 2-7 = doctors, 8-15 = patients
        var created = new DateTime(2026, 1, 15);

        builder.HasData(
            NewUser(1, "System Administrator", "admin@clinic.test", "0790000001", RoleNames.AdminId, AdminHash, true, created),

            NewUser(2, "Dr. Layla Haddad", "layla.haddad@clinic.test", "0791000001", RoleNames.DoctorId, DoctorHash, true, created),
            NewUser(3, "Dr. Karim Nasser", "karim.nasser@clinic.test", "0791000002", RoleNames.DoctorId, DoctorHash, true, created),
            NewUser(4, "Dr. Sara Mansour", "sara.mansour@clinic.test", "0791000003", RoleNames.DoctorId, DoctorHash, true, created),
            NewUser(5, "Dr. Omar Khalil", "omar.khalil@clinic.test", "0791000004", RoleNames.DoctorId, DoctorHash, true, created),
            NewUser(6, "Dr. Huda Salem", "huda.salem@clinic.test", "0791000005", RoleNames.DoctorId, DoctorHash, true, created),
            NewUser(7, "Dr. Tariq Yousef", "tariq.yousef@clinic.test", "0791000006", RoleNames.DoctorId, DoctorHash, false, created), // inactive

            NewUser(8, "Rania Mahmoud", "rania.mahmoud@clinic.test", "0792000001", RoleNames.PatientId, PatientHash, true, created),
            NewUser(9, "Omar Said", "omar.said@clinic.test", "0792000002", RoleNames.PatientId, PatientHash, true, created),
            NewUser(10, "Dina Khoury", "dina.khoury@clinic.test", "0792000003", RoleNames.PatientId, PatientHash, true, created),
            NewUser(11, "Yousef Ali", "yousef.ali@clinic.test", "0792000004", RoleNames.PatientId, PatientHash, true, created),
            NewUser(12, "Maya Fares", "maya.fares@clinic.test", "0792000005", RoleNames.PatientId, PatientHash, true, created),
            NewUser(13, "Ziad Barakat", "ziad.barakat@clinic.test", "0792000006", RoleNames.PatientId, PatientHash, true, created),
            NewUser(14, "Lina Hamdan", "lina.hamdan@clinic.test", "0792000007", RoleNames.PatientId, PatientHash, true, created),
            NewUser(15, "Rami Jaber", "rami.jaber@clinic.test", "0792000008", RoleNames.PatientId, PatientHash, false, created)); // inactive
    }

    // Small helper just to keep each seed row on one line
    private static User NewUser(int id, string name, string email, string phone,
                                int roleId, string hash, bool isActive, DateTime createdAt)
    {
        return new User
        {
            Id = id,
            FullName = name,
            Email = email,
            Phone = phone,
            RoleId = roleId,
            PasswordHash = hash,
            IsActive = isActive,
            CreatedAt = createdAt
        };
    }
}
