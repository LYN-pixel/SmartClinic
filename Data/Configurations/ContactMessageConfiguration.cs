using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.FullName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(200).IsRequired();
        builder.Property(m => m.Subject).HasMaxLength(150).IsRequired();
        builder.Property(m => m.Message).HasMaxLength(2000).IsRequired();

        builder.HasIndex(m => m.IsRead);

        // ---------- Seed data ----------
        builder.HasData(
            new ContactMessage
            {
                Id = 1, FullName = "Laith Omari", Email = "laith.omari@example.com",
                Subject = "Working hours on holidays",
                Message = "Are you open during the public holidays this month?",
                IsRead = false, CreatedAt = new DateTime(2026, 10, 16, 9, 30, 0)
            },
            new ContactMessage
            {
                Id = 2, FullName = "Hala Rashid", Email = "hala.rashid@example.com",
                Subject = "Pediatric vaccinations",
                Message = "Which vaccinations can I book online for a 6-month-old?",
                IsRead = false, CreatedAt = new DateTime(2026, 10, 14, 14, 10, 0)
            },
            new ContactMessage
            {
                Id = 3, FullName = "Adel Nimer", Email = "adel.nimer@example.com",
                Subject = "Thank you",
                Message = "Just wanted to thank the team for the excellent care last week.",
                IsRead = true, CreatedAt = new DateTime(2026, 10, 8, 11, 0, 0)
            });
    }
}
