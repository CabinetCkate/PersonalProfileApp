using Microsoft.AspNetCore.Http;

namespace PersonalProfileApp.Services;

public class ImageUploadService : IImageUploadService
{
    private const long MaxFileSize = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png"];

    public async Task<(bool IsValid, string? Error)> ValidateAsync(IFormFile? file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return (false, "Сурет файлын таңдаңыз.");
        }

        if (file.Length > MaxFileSize)
        {
            return (false, "Сурет өлшемі 2 MB-тан аспауы керек.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return (false, "Тек .jpg, .jpeg немесе .png кеңейтімі рұқсат етіледі.");
        }

        if (!AllowedContentTypes.Contains(file.ContentType?.ToLowerInvariant()))
        {
            return (false, "Файл түрі тек JPEG немесе PNG болуы керек.");
        }

        await using var stream = file.OpenReadStream();
        var header = new byte[8];
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
        if (read < 3)
        {
            return (false, "Файл мазмұны суретке жатпайды.");
        }

        var isPng = read >= 8 &&
                    header[0] == 0x89 && header[1] == 0x50 &&
                    header[2] == 0x4E && header[3] == 0x47;
        var isJpeg = read >= 3 &&
                     header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;

        if (extension == ".png" && !isPng)
        {
            return (false, "Файлдың мазмұны PNG форматымен сәйкес емес.");
        }

        if ((extension is ".jpg" or ".jpeg") && !isJpeg)
        {
            return (false, "Файлдың мазмұны JPEG форматымен сәйкес емес.");
        }

        return (true, null);
    }

    public async Task<string> SaveAsync(IFormFile file, string webRootPath, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var uploadDirectory = Path.Combine(webRootPath, "uploads");
        Directory.CreateDirectory(uploadDirectory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadDirectory, fileName);
        try
        {
            await using var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(stream, cancellationToken);
        }
        catch
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
            throw;
        }

        return $"/uploads/{fileName}";
    }

    public void Delete(string? relativePath, string webRootPath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var fileName = Path.GetFileName(relativePath);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        var fullPath = Path.Combine(webRootPath, "uploads", fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
