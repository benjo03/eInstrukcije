using System.ComponentModel.DataAnnotations;

namespace Market.Shared.Options;

/// <summary>Typed file storage settings from the "FileStorage" section.</summary>
public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    /// <summary>Folder (relative to the content root, or absolute) that holds uploaded files.</summary>
    [Required] public string RootPath { get; init; } = "Uploads";

    /// <summary>URL prefix under which the folder is served.</summary>
    [Required, RegularExpression("^/[a-z0-9/_-]+$")] public string RequestPath { get; init; } = "/uploads";

    /// <summary>Maximum size of one uploaded image in bytes (default 5 MB).</summary>
    [Range(1, 20 * 1024 * 1024)] public int MaxBytes { get; init; } = 5 * 1024 * 1024;
}
