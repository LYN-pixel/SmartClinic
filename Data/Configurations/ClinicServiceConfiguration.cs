using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class ClinicServiceConfiguration : IEntityTypeConfiguration<ClinicService>
{
    public void Configure(EntityTypeBuilder<ClinicService> builder)
    {
        builder.ToTable("Services");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(500).IsRequired();
        builder.Property(s => s.IconOrImagePath).HasMaxLength(260);

        builder.HasData(
            new ClinicService { Id = 1, DisplayOrder = 1, Title = "General Consultation", IconOrImagePath = "bi-stethoscope",
                Description = "Talk to a general practitioner about symptoms, prescriptions and check-ups." },
            new ClinicService { Id = 2, DisplayOrder = 2, Title = "Specialist Care", IconOrImagePath = "bi-person-heart",
                Description = "Book directly with specialists in cardiology, dermatology, pediatrics and more." },
            new ClinicService { Id = 3, DisplayOrder = 3, Title = "Online Booking", IconOrImagePath = "bi-calendar-check",
                Description = "Choose a doctor, pick a free time slot and confirm in under a minute." },
            new ClinicService { Id = 4, DisplayOrder = 4, Title = "Vaccinations", IconOrImagePath = "bi-shield-plus",
                Description = "Routine and travel vaccinations for children and adults." },
            new ClinicService { Id = 5, DisplayOrder = 5, Title = "Health Check-ups", IconOrImagePath = "bi-clipboard2-heart",
                Description = "Complete check-up packages with a clear follow-up plan." });
    }
}
