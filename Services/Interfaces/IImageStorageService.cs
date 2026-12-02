using SmartClinic.Services.Common;

namespace SmartClinic.Services.Interfaces;

public interface IImageStorageService
{
    /// <summary>Validates (type, size, real image header) and saves under wwwroot/uploads/{folder}.</summary>
    Task<ImageUploadResult> SaveAsync(IFormFile file, string folder);

    /// <summary>Deletes a previously saved image. Safe to call with null or an unknown path.</summary>
    void Delete(string? relativePath);
}
