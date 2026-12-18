using Fooda.Application.Common.Interfaces;
using FluentValidation;

namespace Fooda.Application.Common.Validation;

/// <summary>
/// Uploaded files are served back from the API's own origin, chosen content type following the
/// extension, so both the extension and the leading bytes must identify an image.
/// </summary>
public static class ImageFileRules
{
    public const int MaxBytes = 2 * 1024 * 1024;

    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    public static IRuleBuilderOptions<T, IUploadedFile?> MustBeAllowedImage<T>(this IRuleBuilder<T, IUploadedFile?> rule) =>
        rule
            .Must(file => file is null || file.Length <= MaxBytes)
            .WithMessage("The image must not be larger than 2 MB.")
            .Must(file => file is null || IsImage(file))
            .WithMessage("The image must be a jpg, png, gif or webp file.");

    private static bool IsImage(IUploadedFile file)
    {
        if (!Extensions.Contains(Path.GetExtension(file.FileName), StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        Span<byte> header = stackalloc byte[12];
        using var stream = file.OpenReadStream();
        var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        ReadOnlySpan<byte> bytes = header[..read];

        return bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
            || bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
            || bytes.StartsWith("GIF87a"u8)
            || bytes.StartsWith("GIF89a"u8)
            || (bytes.Length == 12 && bytes.StartsWith("RIFF"u8) && bytes[8..].SequenceEqual("WEBP"u8));
    }
}
