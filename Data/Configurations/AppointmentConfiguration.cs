using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;
using SmartClinic.Models.Enums;

namespace SmartClinic.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AppointmentDate).HasColumnType("date");
        builder.Property(a => a.AppointmentTime).HasColumnType("time(0)");
        builder.Property(a => a.Notes).HasMaxLength(500);

        // C# enum <-> readable text in the database ('Pending', 'Accepted', ...)
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Appointments are history: never cascade-delete them
        builder.HasOne(a => a.Doctor)
               .WithMany(d => d.Appointments)
               .HasForeignKey(a => a.DoctorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Patient)
               .WithMany(p => p.Appointments)
               .HasForeignKey(a => a.PatientId)
               .OnDelete(DeleteBehavior.Restrict);

        // No double booking: only ONE active appointment per doctor, date and time.
        // Rejected and Cancelled rows are excluded, so their slot becomes free again.
        var active = $"'{nameof(AppointmentStatus.Pending)}'," +
                     $"'{nameof(AppointmentStatus.Accepted)}'," +
                     $"'{nameof(AppointmentStatus.Completed)}'";

        builder.HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.AppointmentTime })
               .IsUnique()
               .HasDatabaseName("UX_Appointments_ActiveSlot")
               .HasFilter($"[Status] IN ({active})");

        // Indexes for dashboard and list queries
        builder.HasIndex(a => new { a.PatientId, a.AppointmentDate });
        builder.HasIndex(a => a.AppointmentDate);
        builder.HasIndex(a => a.Status);

        // ---------- Seed data ----------
        // 33 appointments from June to November 2026 so the charts have history.
        // Dates are fixed (HasData needs constants). Past dates are Completed / Cancelled /
        // Rejected; dates from 19 Oct 2026 on are Pending / Accepted (one Cancelled).
        // Rule checked by hand: no doctor has two active appointments at the same date and time.
        builder.HasData(
            Appt(1, 1, 1, new DateOnly(2026, 6, 8), new TimeOnly(9, 0), AppointmentStatus.Completed),
            Appt(2, 2, 2, new DateOnly(2026, 6, 15), new TimeOnly(10, 0), AppointmentStatus.Completed),
            Appt(3, 3, 3, new DateOnly(2026, 6, 24), new TimeOnly(11, 30), AppointmentStatus.Cancelled),
            Appt(4, 4, 4, new DateOnly(2026, 7, 6), new TimeOnly(9, 30), AppointmentStatus.Completed),
            Appt(5, 5, 1, new DateOnly(2026, 7, 14), new TimeOnly(10, 30), AppointmentStatus.Completed),
            Appt(6, 1, 5, new DateOnly(2026, 7, 21), new TimeOnly(12, 0), AppointmentStatus.Completed),
            Appt(7, 6, 2, new DateOnly(2026, 7, 28), new TimeOnly(9, 0), AppointmentStatus.Rejected),
            Appt(8, 2, 3, new DateOnly(2026, 8, 4), new TimeOnly(10, 0), AppointmentStatus.Completed),
            Appt(9, 7, 4, new DateOnly(2026, 8, 11), new TimeOnly(11, 0), AppointmentStatus.Completed),
            Appt(10, 3, 1, new DateOnly(2026, 8, 13), new TimeOnly(9, 30), AppointmentStatus.Completed),
            Appt(11, 4, 5, new DateOnly(2026, 8, 19), new TimeOnly(12, 30), AppointmentStatus.Cancelled),
            Appt(12, 5, 2, new DateOnly(2026, 8, 26), new TimeOnly(10, 0), AppointmentStatus.Completed),
            Appt(13, 6, 3, new DateOnly(2026, 9, 2), new TimeOnly(9, 0), AppointmentStatus.Completed),
            Appt(14, 1, 4, new DateOnly(2026, 9, 8), new TimeOnly(10, 30), AppointmentStatus.Completed),
            Appt(15, 7, 1, new DateOnly(2026, 9, 10), new TimeOnly(11, 0), AppointmentStatus.Completed),
            Appt(16, 2, 5, new DateOnly(2026, 9, 15), new TimeOnly(9, 30), AppointmentStatus.Completed),
            Appt(17, 3, 2, new DateOnly(2026, 9, 22), new TimeOnly(12, 0), AppointmentStatus.Rejected),
            Appt(18, 4, 3, new DateOnly(2026, 9, 29), new TimeOnly(10, 0), AppointmentStatus.Completed),
            Appt(19, 5, 4, new DateOnly(2026, 10, 1), new TimeOnly(9, 0), AppointmentStatus.Completed),
            Appt(20, 6, 1, new DateOnly(2026, 10, 6), new TimeOnly(10, 30), AppointmentStatus.Completed),
            Appt(21, 1, 2, new DateOnly(2026, 10, 8), new TimeOnly(11, 30), AppointmentStatus.Completed),
            Appt(22, 7, 5, new DateOnly(2026, 10, 13), new TimeOnly(9, 30), AppointmentStatus.Cancelled),
            Appt(23, 2, 3, new DateOnly(2026, 10, 15), new TimeOnly(10, 0), AppointmentStatus.Completed),
            Appt(24, 3, 1, new DateOnly(2026, 10, 19), new TimeOnly(9, 0), AppointmentStatus.Accepted),
            Appt(25, 4, 2, new DateOnly(2026, 10, 19), new TimeOnly(10, 0), AppointmentStatus.Pending),
            Appt(26, 5, 3, new DateOnly(2026, 10, 20), new TimeOnly(9, 30), AppointmentStatus.Accepted),
            Appt(27, 6, 4, new DateOnly(2026, 10, 21), new TimeOnly(11, 0), AppointmentStatus.Pending),
            Appt(28, 1, 5, new DateOnly(2026, 10, 22), new TimeOnly(12, 0), AppointmentStatus.Accepted),
            Appt(29, 7, 1, new DateOnly(2026, 10, 26), new TimeOnly(10, 30), AppointmentStatus.Pending),
            Appt(30, 2, 2, new DateOnly(2026, 10, 27), new TimeOnly(9, 0), AppointmentStatus.Pending),
            Appt(31, 3, 4, new DateOnly(2026, 10, 28), new TimeOnly(10, 0), AppointmentStatus.Accepted),
            Appt(32, 4, 5, new DateOnly(2026, 11, 2), new TimeOnly(11, 30), AppointmentStatus.Cancelled),
            Appt(33, 5, 1, new DateOnly(2026, 11, 4), new TimeOnly(9, 30), AppointmentStatus.Pending));
    }

    // Small helper just to keep each seed row on one line
    private static Appointment Appt(int id, int patientId, int doctorId,
                                    DateOnly date, TimeOnly time, AppointmentStatus status)
    {
        // Booked 5 days before the visit, but never after 16 Oct 2026 (the "last seed day")
        var lastSeedDay = new DateTime(2026, 10, 16, 10, 0, 0);
        var created = date.ToDateTime(time).AddDays(-5);
        if (created > lastSeedDay) created = lastSeedDay;

        return new Appointment
        {
            Id = id,
            PatientId = patientId,
            DoctorId = doctorId,
            AppointmentDate = date,
            AppointmentTime = time,
            Status = status,
            CreatedAt = created
        };
    }
}
