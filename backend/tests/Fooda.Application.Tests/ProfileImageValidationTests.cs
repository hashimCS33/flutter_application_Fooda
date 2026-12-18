using Fooda.Application.Common.Interfaces;
using Fooda.Application.Features.Auth.Commands.Register;
using Fooda.Application.Features.Auth.Commands.UpdateProfile;
using FluentValidation;

namespace Fooda.Application.Tests;

public class ProfileImageValidationTests
{
    private const int MaxBytes = 2 * 1024 * 1024;

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0];
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0, 0, 0, 0, 0];
    private static readonly byte[] Gif = "GIF89a______"u8.ToArray();
    private static readonly byte[] Webp = "RIFF____WEBP"u8.ToArray();
    private static readonly byte[] Html = "<script>alert(1)</script>"u8.ToArray();

    private sealed class FakeFile(string fileName, byte[] content, long? length = null) : IUploadedFile
    {
        public string FileName => fileName;

        public long Length => length ?? content.Length;

        public Stream OpenReadStream() => new MemoryStream(content);
    }

    // Only the Image rules run, so no database or current user is needed.
    private static async Task<List<bool>> Validate(IUploadedFile? image)
    {
        var register = await new RegisterCommandValidator(null!).ValidateAsync(
            new RegisterCommand("a", "a@b.com", null, "secret1", image),
            o => o.IncludeProperties(x => x.Image));
        var update = await new UpdateProfileCommandValidator(null!, null!).ValidateAsync(
            new UpdateProfileCommand(null, null, null, null, null, image, false),
            o => o.IncludeProperties(x => x.Image));

        return new List<bool> { register.IsValid, update.IsValid };
    }

    public static TheoryData<string, byte[]> Images => new()
    {
        { "a.png", Png }, { "a.jpg", Jpeg }, { "a.JPEG", Jpeg }, { "a.gif", Gif }, { "a.webp", Webp },
    };

    public static TheoryData<string, byte[]> NonImages => new()
    {
        { "x.html", Html }, { "x.svg", Html }, { "x.html", Png }, { "x", Png },
        { "x.png", Html }, { "x.png", [] },
    };

    [Theory]
    [MemberData(nameof(Images))]
    public async Task Accepts_real_images(string name, byte[] content) =>
        Assert.Equal([true, true], await Validate(new FakeFile(name, content)));

    [Theory]
    [MemberData(nameof(NonImages))]
    public async Task Rejects_anything_that_is_not_an_allowed_image(string name, byte[] content) =>
        Assert.Equal([false, false], await Validate(new FakeFile(name, content)));

    [Fact]
    public async Task Accepts_an_image_of_exactly_2_MB() =>
        Assert.Equal([true, true], await Validate(new FakeFile("a.png", Png, MaxBytes)));

    [Fact]
    public async Task Rejects_an_image_over_2_MB() =>
        Assert.Equal([false, false], await Validate(new FakeFile("a.png", Png, MaxBytes + 1)));

    [Fact]
    public async Task Image_stays_optional() =>
        Assert.Equal([true, true], await Validate(null));
}
