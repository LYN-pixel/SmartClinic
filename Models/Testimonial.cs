namespace SmartClinic.Models;

public class Testimonial
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? ImagePath { get; set; }
    public bool IsVisible { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
