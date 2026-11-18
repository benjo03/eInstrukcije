using Market.Application.Common.Images;
using Market.Shared.Options;
using Microsoft.Extensions.Options;

namespace Market.Application.Modules.Identity.Users.Commands.UploadMyProfileImage;

public sealed class UploadMyProfileImageCommandValidator : AbstractValidator<UploadMyProfileImageCommand>
{
    public UploadMyProfileImageCommandValidator(IOptions<FileStorageOptions> options)
    {
        var maxBytes = options.Value.MaxBytes;

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Image file is required.")
            .Must(c => c.Length <= maxBytes)
            .WithMessage($"Image can be up to {maxBytes / (1024 * 1024)} MB.")
            .Must(c => ImageSignature.Detect(c) is not null)
            .WithMessage("File must be a JPEG, PNG, GIF or WebP image.");
    }
}
