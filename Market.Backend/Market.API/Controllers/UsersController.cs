using Market.Application.Modules.Identity.Users.Commands.UploadMyProfileImage;
using Market.Application.Modules.Identity.Users.Queries.CheckUsername;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpGet("check-username")]
    [AllowAnonymous]
    public async Task<CheckUsernameQueryDto> CheckUsername([FromQuery] CheckUsernameQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// Replaces the profile image of the logged-in user (any role). Multipart field name: "file".
    /// The user comes from the token. Type and size are validated in the command validator.
    /// </summary>
    [HttpPost("me/profile-image")]
    [Authorize]
    [RequestSizeLimit(6 * 1024 * 1024)] // a little above the 5 MB image limit to leave room for multipart overhead
    [Consumes("multipart/form-data")]
    public async Task<UploadMyProfileImageCommandDto> UploadMyProfileImage(IFormFile? file, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        if (file is not null)
            await file.CopyToAsync(buffer, ct);

        return await sender.Send(new UploadMyProfileImageCommand { Content = buffer.ToArray() }, ct);
    }
}
