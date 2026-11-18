namespace Market.Application.Common.Images;

/// <summary>
/// Detects the real image type from the first bytes of a file (magic bytes).
/// The file name and the content type sent by the client are never used. SVG is not supported on purpose.
/// </summary>
public static class ImageSignature
{
    private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    public static ImageFormat? Detect(ReadOnlySpan<byte> data)
    {
        // JPEG: FF D8 FF
        if (data.Length >= 3 && data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
            return ImageFormat.Jpeg;

        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (data.Length >= 8 && data[..8].SequenceEqual(PngSignature))
            return ImageFormat.Png;

        // GIF: "GIF87a" or "GIF89a"
        if (data.Length >= 6
            && data[..4].SequenceEqual("GIF8"u8)
            && (data[4] == (byte)'7' || data[4] == (byte)'9')
            && data[5] == (byte)'a')
            return ImageFormat.Gif;

        // WebP: "RIFF" + 4 size bytes + "WEBP"
        if (data.Length >= 12
            && data[..4].SequenceEqual("RIFF"u8)
            && data.Slice(8, 4).SequenceEqual("WEBP"u8))
            return ImageFormat.WebP;

        return null;
    }

    public static string Extension(ImageFormat format) => format switch
    {
        ImageFormat.Jpeg => ".jpg",
        ImageFormat.Png => ".png",
        ImageFormat.Gif => ".gif",
        ImageFormat.WebP => ".webp",
        _ => throw new ArgumentOutOfRangeException(nameof(format))
    };
}
