namespace SmartClinic.Services.Common;

public class ImageUploadResult
{
    public bool Succeeded { get; private init; }
    public string Message { get; private init; } = string.Empty;

    /// <summary>Web path saved in the database, e.g. /uploads/doctors/3f2a....jpg</summary>
    public string? Path { get; private init; }

    public static ImageUploadResult Ok(string path) => new() { Succeeded = true, Path = path };
    public static ImageUploadResult Fail(string message) => new() { Succeeded = false, Message = message };
}
