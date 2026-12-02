using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;

namespace SmartClinic.Services;

public class ImageStorageService : IImageStorageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxBytes = 2 * 1024 * 1024;   // 2 MB

    private readonly IWebHostEnvironment _env;

    public ImageStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<ImageUploadResult> SaveAsync(IFormFile file, string folder)
    {
        if (file.Length == 0)
            return ImageUploadResult.Fail("The selected file is empty.");

        if (file.Length > MaxBytes)
            return ImageUploadResult.Fail("The image must be 2 MB or smaller.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return ImageUploadResult.Fail("Only JPG, PNG or WEBP images are allowed.");

        // The extension can be faked (a .exe renamed to .jpg), so the first bytes are checked too
        if (!await HasValidSignatureAsync(file, extension))
            return ImageUploadResult.Fail("The file is not a valid image.");

        var folderPath = Path.Combine(_env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(folderPath);

        // A random name: never trust the uploaded file name
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var fullPath = Path.Combine(folderPath, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return ImageUploadResult.Ok($"/uploads/{folder}/{fileName}");
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/"))
            return;

        var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
        var fullPath = Path.GetFullPath(Path.Combine(
            _env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        // Never delete anything outside the uploads folder
        if (!fullPath.StartsWith(uploadsRoot + Path.DirectorySeparatorChar))
            return;

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private static async Task<bool> HasValidSignatureAsync(IFormFile file, string extension)
    {
        var header = new byte[12];

        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header, 0, header.Length);
        if (read < header.Length) return false;

        return extension switch
        {
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png"  => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
            ".webp" => header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                    && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }
}
