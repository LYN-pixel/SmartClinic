using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
{
    public void Configure(EntityTypeBuilder<Specialty> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.Property(s => s.IconOrImagePath).HasMaxLength(260);

        // "Add: name required and unique" is guaranteed by the database as well
        builder.HasIndex(s => s.Name).IsUnique();

        builder.HasData(
            new Specialty { Id = 1, Name = "Cardiology", IsActive = true, IconOrImagePath = "bi-heart-pulse",
                Description = "Diagnosis and treatment of heart and blood-vessel conditions." },
            new Specialty { Id = 2, Name = "Dermatology", IsActive = true, IconOrImagePath = "bi-bandaid",
                Description = "Skin, hair and nail conditions, including allergies and acne." },
            new Specialty { Id = 3, Name = "Pediatrics", IsActive = true, IconOrImagePath = "bi-emoji-smile",
                Description = "Medical care for infants, children and teenagers." },
            new Specialty { Id = 4, Name = "Orthopedics", IsActive = true, IconOrImagePath = "bi-person-walking",
                Description = "Bones, joints, muscles and sports injuries." },
            new Specialty { Id = 5, Name = "Neurology", IsActive = true, IconOrImagePath = "bi-lightning",
                Description = "Disorders of the brain, spinal cord and nerves." },
            new Specialty { Id = 6, Name = "General Medicine", IsActive = true, IconOrImagePath = "bi-clipboard2-pulse",
                Description = "First point of contact for everyday health problems and check-ups." },
            new Specialty { Id = 7, Name = "Dentistry", IsActive = true, IconOrImagePath = "bi-emoji-laughing",
                Description = "Oral health, dental treatment and cosmetic dentistry." },
            new Specialty { Id = 8, Name = "Ophthalmology", IsActive = true, IconOrImagePath = "bi-eye",
                Description = "Eye examinations, vision correction and eye disease treatment." });
    }
}
