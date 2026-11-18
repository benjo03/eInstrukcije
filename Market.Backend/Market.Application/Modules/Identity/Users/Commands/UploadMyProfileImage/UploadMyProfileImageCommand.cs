namespace Market.Application.Modules.Identity.Users.Commands.UploadMyProfileImage;

/// <summary>
/// Replaces the profile image of the current user. The user comes from the token, never from the request.
/// </summary>
public sealed class UploadMyProfileImageCommand : IRequest<UploadMyProfileImageCommandDto>
{
    public required byte[] Content { get; set; }
}
