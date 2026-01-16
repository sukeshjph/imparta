using TaskApi.DTOs;

namespace TaskApi.Services;

public class ProfileService : IProfileService
{
    private readonly IWebHostEnvironment _env;
    private static readonly string[] AllowedContentTypes =
        ["image/jpeg", "image/png", "image/gif", "image/webp"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public ProfileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<UploadImageResponseDto> UploadImageAsync(IFormFile file)
    {
        ValidateFile(file);

        var uploadsFolder = GetUploadsFolder();
        Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"profile{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        DeleteExistingProfileImages(uploadsFolder);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return new UploadImageResponseDto($"/uploads/{fileName}");
    }

    public ProfileImageResponseDto GetImage()
    {
        var uploadsFolder = GetUploadsFolder();

        if (!Directory.Exists(uploadsFolder))
        {
            return new ProfileImageResponseDto(null);
        }

        var profileImage = Directory.GetFiles(uploadsFolder, "profile.*").FirstOrDefault();
        if (profileImage == null)
        {
            return new ProfileImageResponseDto(null);
        }

        var fileName = Path.GetFileName(profileImage);
        return new ProfileImageResponseDto($"/uploads/{fileName}");
    }

    private void ValidateFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("No file uploaded");
        }

        if (!AllowedContentTypes.Contains(file.ContentType.ToLower()))
        {
            throw new ArgumentException("Only image files are allowed");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new ArgumentException("File size must be less than 5MB");
        }
    }

    private string GetUploadsFolder()
    {
        return Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
    }

    private static void DeleteExistingProfileImages(string uploadsFolder)
    {
        var existingFiles = Directory.GetFiles(uploadsFolder, "profile.*");
        foreach (var existingFile in existingFiles)
        {
            File.Delete(existingFile);
        }
    }
}
