namespace SmartClinic.ViewModels.Content;

public class TestimonialItemViewModel
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int Rating { get; set; }
    public bool IsVisible { get; set; }
    public DateTime CreatedAt { get; set; }
}
