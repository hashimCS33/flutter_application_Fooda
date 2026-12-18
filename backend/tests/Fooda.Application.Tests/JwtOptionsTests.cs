using Fooda.Infrastructure.Identity;

namespace Fooda.Application.Tests;

public class JwtOptionsTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("too-short")]
    public void Rejects_a_missing_or_short_secret(string secret) =>
        Assert.Throws<InvalidOperationException>(() => new JwtOptions { Secret = secret }.EnsureValidSecret());

    [Fact]
    public void Accepts_a_32_byte_secret() =>
        new JwtOptions { Secret = new string('k', 32) }.EnsureValidSecret();
}
