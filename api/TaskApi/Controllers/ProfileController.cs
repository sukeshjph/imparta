using Microsoft.AspNetCore.Mvc;
using TaskApi.DTOs;
using TaskApi.Services;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpPost("image")]
    public async Task<ActionResult<UploadImageResponseDto>> UploadImage(IFormFile file)
    {
        try
        {
            var result = await _profileService.UploadImageAsync(file);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("image")]
    public ActionResult<ProfileImageResponseDto> GetImage()
    {
        return Ok(_profileService.GetImage());
    }
}
