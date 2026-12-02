using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.AvailableDate).HasColumnType("date");
        builder.Property(s => s.StartTime).HasColumnType("time(0)");
        builder.Property(s => s.EndTime).HasColumnType("time(0)");

        // Schedules belong to the doctor, so they are deleted together with the doctor
        builder.HasOne(s => s.Doctor)
               .WithMany(d => d.Schedules)
               .HasForeignKey(s => s.DoctorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.DoctorId, s.AvailableDate });

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_DoctorSchedules_TimeRange", "[EndTime] > [StartTime]");
            t.HasCheckConstraint("CK_DoctorSchedules_SlotMinutes", "[SlotMinutes] BETWEEN 5 AND 240");
        });

        // ---------- Seed data ----------
        // Doctors 1-5 (doctor 6 is inactive) are available Monday to Friday,
        // 09:00-13:00 with 30-minute slots, from 19 Oct 2026 to 13 Nov 2026.
        // The loop is fixed and always produces the same rows, so HasData is happy.
        var schedules = new List<DoctorSchedule>();
        var nextId = 1;

        for (var doctorId = 1; doctorId <= 5; doctorId++)
        {
            var date = new DateOnly(2026, 10, 19);

            while (date <= new DateOnly(2026, 11, 13))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    schedules.Add(new DoctorSchedule
                    {
                        Id = nextId++,
                        DoctorId = doctorId,
                        AvailableDate = date,
                        StartTime = new TimeOnly(9, 0),
                        EndTime = new TimeOnly(13, 0),
                        SlotMinutes = 30,
                        IsAvailable = true
                    });
                }

                date = date.AddDays(1);
            }
        }

        builder.HasData(schedules);
    }
}
