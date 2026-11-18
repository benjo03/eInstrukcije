using Market.Application.Abstractions;
using Market.Application.Common.Images;
using Market.Shared.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Market.Infrastructure.Files;

/// <summary>
/// Saves images to {RootPath}/images/{guid}.{ext} on the local disk.
/// File names are generated here; callers never supply a name or a path.
/// </summary>
public sealed class LocalFileStorage : IFileStorage
{
    private const string ImagesFolder = "images";

    private readonly string _imagesDirectory;
    private readonly string _imagesUrlPrefix;
    private readonly ILogger<LocalFileStorage> _logger;

    public LocalFileStorage(
        IOptions<FileStorageOptions> options,
        IHostEnvironment env,
        ILogger<LocalFileStorage> logger)
    {
        _logger = logger;

        var root = Path.GetFullPath(options.Value.RootPath, env.ContentRootPath);
        _imagesDirectory = Path.Combine(root, ImagesFolder);
        _imagesUrlPrefix = $"{options.Value.RequestPath.TrimEnd('/')}/{ImagesFolder}/";

        Directory.CreateDirectory(_imagesDirectory);
    }

    public async Task<string> SaveImageAsync(byte[] content, ImageFormat format, CancellationToken ct)
    {
        var fileName = Guid.NewGuid().ToString("N") + ImageSignature.Extension(format);
        var fullPath = Path.Combine(_imagesDirectory, fileName);

        // CreateNew: never overwrite an existing file.
        await using var stream = new FileStream(
            fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await stream.WriteAsync(content, ct);

        return _imagesUrlPrefix + fileName;
    }

    public Task DeleteAsync(string? relativeUrl, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl)
            || !relativeUrl.StartsWith(_imagesUrlPrefix, StringComparison.Ordinal))
            return Task.CompletedTask; // not one of ours (for example seed data)

        try
        {
            var rest = relativeUrl.Substring(_imagesUrlPrefix.Length);

            // Only a plain file name is accepted, so "..", "/" and "\" can never leave the images folder.
            if (string.IsNullOrEmpty(rest) || rest != Path.GetFileName(rest))
                return Task.CompletedTask;

            var fullPath = Path.GetFullPath(Path.Combine(_imagesDirectory, rest));
            if (!fullPath.StartsWith(_imagesDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                return Task.CompletedTask;

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not delete image {Url}.", relativeUrl);
        }

        return Task.CompletedTask;
    }
}
