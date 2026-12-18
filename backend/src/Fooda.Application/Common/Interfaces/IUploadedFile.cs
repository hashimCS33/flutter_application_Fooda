namespace Fooda.Application.Common.Interfaces;

/// <summary>
/// Framework-agnostic view of an uploaded file so Application handlers never depend on
/// ASP.NET Core's IFormFile. The Api layer adapts IFormFile to this interface.
/// </summary>
public interface IUploadedFile
{
    string FileName { get; }

    long Length { get; }

    Stream OpenReadStream();
}
