using Fooda.Application.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace Fooda.Infrastructure.Files;

/// <summary>
/// Saves uploaded files to disk under wwwroot/storage/{folder}, mirroring Laravel's
/// `Storage::disk('public')` + public/storage symlink convention so the resulting URLs
/// (`{PublicBaseUrl}/storage/{folder}/{file}`) match what the Flutter app already expects.
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private const string StorageSegment = "storage";

    private readonly FileStorageOptions _options;

    public LocalFileStorageService(IOptions<FileStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<string> SaveAsync(IUploadedFile file, string folder, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var relativePath = $"{folder}/{fileName}";

        var directory = Path.Combine(_options.RootPath, StorageSegment, folder);
        Directory.CreateDirectory(directory);

        var fullPath = Path.Combine(directory, fileName);

        await using var source = file.OpenReadStream();
        await using var destination = File.Create(fullPath);
        await source.CopyToAsync(destination, cancellationToken);

        return relativePath;
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var fullPath = Path.Combine(_options.RootPath, StorageSegment, relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    public string? BuildPublicUrl(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return null;
        }

        return $"{_options.PublicBaseUrl.TrimEnd('/')}/{StorageSegment}/{relativePath.TrimStart('/')}";
    }
}
