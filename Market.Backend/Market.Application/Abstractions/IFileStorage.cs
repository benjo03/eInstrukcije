using Market.Application.Common.Images;

namespace Market.Application.Abstractions;

/// <summary>
/// Stores uploaded files. Callers never choose a file name or a path.
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Saves already validated image bytes under a generated name.
    /// Returns the relative URL (for example "/uploads/images/{guid}.png").
    /// </summary>
    Task<string> SaveImageAsync(byte[] content, ImageFormat format, CancellationToken ct);

    /// <summary>
    /// Deletes a file previously returned by <see cref="SaveImageAsync"/>.
    /// Best effort: unknown or foreign URLs are ignored, errors are logged and not thrown.
    /// </summary>
    Task DeleteAsync(string? relativeUrl, CancellationToken ct);
}
