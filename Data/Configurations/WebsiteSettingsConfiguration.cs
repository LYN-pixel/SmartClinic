using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class WebsiteSettingsConfiguration : IEntityTypeConfiguration<WebsiteSettings>
{
    public void Configure(EntityTypeBuilder<WebsiteSettings> builder)
    {
        builder.HasKey(w => w.Id);

        // The id is always 1 (never generated), and the table can only ever hold that one row
        builder.Property(w => w.Id).ValueGeneratedNever();
        builder.ToTable(t => t.HasCheckConstraint("CK_WebsiteSettings_SingleRow", "[Id] = 1"));

        builder.Property(w => w.ClinicName).HasMaxLength(100).IsRequired();
        builder.Property(w => w.HeroTitle).HasMaxLength(150).IsRequired();
        builder.Property(w => w.HeroText).HasMaxLength(500).IsRequired();
        builder.Property(w => w.AboutText).HasMaxLength(2000).IsRequired();
        builder.Property(w => w.Address).HasMaxLength(250).IsRequired();
        builder.Property(w => w.Phone).HasMaxLength(20).IsRequired();
        builder.Property(w => w.Email).HasMaxLength(200).IsRequired();
        builder.Property(w => w.WorkingHours).HasMaxLength(200).IsRequired();

        builder.HasData(new WebsiteSettings
        {
            Id = 1,
            ClinicName = "Smart Clinic",
            HeroTitle = "Your health, scheduled the smart way",
            HeroText = "Find the right doctor, see real availability and book your appointment online in a few clicks.",
            AboutText = "Smart Clinic brings experienced doctors from many specialties together in one place. " +
                        "Our online system lets patients book and manage appointments, and lets doctors focus on care instead of paperwork.",
            Address = "12 Health Street, Amman",
            Phone = "0650000000",
            Email = "info@clinic.test",
            WorkingHours = "Mon - Fri, 09:00 - 17:00"
        });
    }
}
