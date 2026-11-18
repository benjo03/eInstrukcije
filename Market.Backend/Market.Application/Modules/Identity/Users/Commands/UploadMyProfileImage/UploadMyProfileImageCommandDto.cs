namespace Market.Application.Modules.Identity.Users.Commands.UploadMyProfileImage;

public sealed class UploadMyProfileImageCommandDto
{
    /// <summary>Relative URL, for example "/uploads/images/{guid}.png".</summary>
    public required string ProfileImageUrl { get; init; }
}
