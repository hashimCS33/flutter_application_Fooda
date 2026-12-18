using Fooda.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Fooda.Api.Common;

/// <summary>Adapts ASP.NET Core's IFormFile to the framework-agnostic IUploadedFile port
/// so Application handlers never take a dependency on Microsoft.AspNetCore.Http.</summary>
public class FormFileUploadedFile : IUploadedFile
{
    private readonly IFormFile _file;

    public FormFileUploadedFile(IFormFile file)
    {
        _file = file;
    }

    public string FileName => _file.FileName;

    public long Length => _file.Length;

    public Stream OpenReadStream() => _file.OpenReadStream();
}
