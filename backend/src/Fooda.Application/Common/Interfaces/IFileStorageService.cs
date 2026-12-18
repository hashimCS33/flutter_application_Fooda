namespace Fooda.Application.Common.Interfaces;

/// <summary>
/// File storage port, replacing Laravel's `Storage::disk('public')`. Infrastructure persists
/// files under wwwroot and returns web-relative paths; it also resolves those paths to the
/// absolute URLs the Flutter app expects (mirrors the `image_url` accessors on the Laravel models).
/// </summary>
public interface IFileStorageService
{
    Task<string> SaveAsync(IUploadedFile file, string folder, CancellationToken cancellationToken);

    void Delete(string? relativePath);

    string? BuildPublicUrl(string? relativePath);
}
