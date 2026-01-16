using TaskApi.DTOs;

namespace TaskApi.Services;

public interface IProfileService
{
    Task<UploadImageResponseDto> UploadImageAsync(IFormFile file);
    ProfileImageResponseDto GetImage();
}
