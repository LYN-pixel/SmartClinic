using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Models;

namespace SmartClinic.Data.Configurations;

public class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.PatientName).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Message).HasMaxLength(1000).IsRequired();
        builder.Property(t => t.ImagePath).HasMaxLength(260);

        builder.ToTable(t => t.HasCheckConstraint("CK_Testimonials_Rating", "[Rating] BETWEEN 1 AND 5"));

        // HasData needs constant values, so CreatedAt is a fixed date here
        builder.HasData(
            new Testimonial { Id = 1, PatientName = "Rania M.", Rating = 5, IsVisible = true,
                CreatedAt = new DateTime(2026, 3, 10),
                Message = "Booking was easy and the doctor was on time. I got my confirmation the same day." },
            new Testimonial { Id = 2, PatientName = "Omar S.", Rating = 5, IsVisible = true,
                CreatedAt = new DateTime(2026, 4, 2),
                Message = "Clear explanations and a friendly team. I could see all my appointments in one place." },
            new Testimonial { Id = 3, PatientName = "Dina K.", Rating = 4, IsVisible = true,
                CreatedAt = new DateTime(2026, 5, 21),
                Message = "Great care for my daughter. I would only ask for more evening slots." },
            new Testimonial { Id = 4, PatientName = "Yousef A.", Rating = 3, IsVisible = false,
                CreatedAt = new DateTime(2026, 6, 8),
                Message = "Good service overall, waiting time could be shorter." });
    }
}
