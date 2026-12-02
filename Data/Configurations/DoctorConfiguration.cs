using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Biography).HasMaxLength(2000);
        builder.Property(d => d.ConsultationInfo).HasMaxLength(500);
        builder.Property(d => d.ImagePath).HasMaxLength(260);

        // Doctor extends User: one-to-one (EF adds a unique index on UserId)
        builder.HasOne(d => d.User)
               .WithOne(u => u.DoctorProfile)
               .HasForeignKey<Doctor>(d => d.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        // "Delete a specialty is blocked while doctors are linked" -> Restrict
        builder.HasOne(d => d.Specialty)
               .WithMany(s => s.Doctors)
               .HasForeignKey(d => d.SpecialtyId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Doctors_YearsOfExperience", "[YearsOfExperience] BETWEEN 0 AND 60"));

        // ---------- Seed data ----------
        // Doctor ids 1-6 use user ids 2-7. SpecialtyId: 1 Cardiology, 2 Dermatology,
        // 3 Pediatrics, 4 Orthopedics, 6 General Medicine, 7 Dentistry.
        // Neurology (5) and Ophthalmology (8) have no doctors on purpose.
        builder.HasData(
            new Doctor
            {
                Id = 1, UserId = 2, SpecialtyId = 1, YearsOfExperience = 15,
                Biography = "Consultant cardiologist focused on prevention, hypertension and heart-failure follow-up.",
                ConsultationInfo = "First visit 40 minutes. Please bring previous ECG or lab reports."
            },
            new Doctor
            {
                Id = 2, UserId = 3, SpecialtyId = 2, YearsOfExperience = 9,
                Biography = "Dermatologist treating acne, eczema, allergies and common skin infections.",
                ConsultationInfo = "Avoid applying creams on the day of the visit."
            },
            new Doctor
            {
                Id = 3, UserId = 4, SpecialtyId = 3, YearsOfExperience = 12,
                Biography = "Pediatrician with a special interest in child nutrition, growth and vaccination.",
                ConsultationInfo = "Please bring the child's vaccination card."
            },
            new Doctor
            {
                Id = 4, UserId = 5, SpecialtyId = 4, YearsOfExperience = 18,
                Biography = "Orthopedic surgeon for sports injuries, joint pain and fracture follow-up.",
                ConsultationInfo = "Bring any X-ray or MRI images you already have."
            },
            new Doctor
            {
                Id = 5, UserId = 6, SpecialtyId = 6, YearsOfExperience = 7,
                Biography = "General practitioner for everyday health problems, check-ups and chronic-disease care.",
                ConsultationInfo = "Standard 20-minute consultation."
            },
            new Doctor
            {
                Id = 6, UserId = 7, SpecialtyId = 7, YearsOfExperience = 5,
                Biography = "Dentist (currently on leave).",
                ConsultationInfo = "Not accepting appointments at the moment."
            });
    }
}
