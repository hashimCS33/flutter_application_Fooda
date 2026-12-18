namespace Fooda.Infrastructure.Files;

/// <summary>
/// File storage configuration bound from appsettings. RootPath is the absolute physical path
/// (Api's wwwroot) files are written under; PublicBaseUrl is the scheme+host used to build
/// absolute URLs returned to the Flutter app (mirrors Laravel's APP_URL-based asset()/Storage::url()).
/// </summary>
public class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    public string RootPath { get; set; } = string.Empty;

    public string PublicBaseUrl { get; set; } = "http://127.0.0.1:8000";
}
