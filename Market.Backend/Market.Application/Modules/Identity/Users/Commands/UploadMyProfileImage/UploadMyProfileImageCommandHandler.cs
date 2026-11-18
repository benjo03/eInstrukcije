using Market.Application.Common.Images;

namespace Market.Application.Modules.Identity.Users.Commands.UploadMyProfileImage;

public sealed class UploadMyProfileImageCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IFileStorage storage)
    : IRequestHandler<UploadMyProfileImageCommand, UploadMyProfileImageCommandDto>
{
    public async Task<UploadMyProfileImageCommandDto> Handle(UploadMyProfileImageCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var user = await ctx.Users.FirstOrDefaultAsync(x => x.Id == userId && x.IsEnabled, ct)
            ?? throw new MarketNotFoundException("User not found or disabled.");

        // The type is detected again here (the validator already checked it),
        // so the stored extension always matches the real content.
        var format = ImageSignature.Detect(request.Content)
            ?? throw new MarketBusinessRuleException("invalid_image", "File must be a JPEG, PNG, GIF or WebP image.");

        var oldUrl = user.ProfileImageUrl;
        var newUrl = await storage.SaveImageAsync(request.Content, format, ct);

        user.ProfileImageUrl = newUrl;

        try
        {
            await ctx.SaveChangesAsync(ct);
        }
        catch
        {
            // The database failed: do not leave an orphan file behind.
            await storage.DeleteAsync(newUrl, CancellationToken.None);
            throw;
        }

        // Only after the commit, so a failed save never loses the old image.
        await storage.DeleteAsync(oldUrl, CancellationToken.None);

        return new UploadMyProfileImageCommandDto { ProfileImageUrl = newUrl };
    }
}
