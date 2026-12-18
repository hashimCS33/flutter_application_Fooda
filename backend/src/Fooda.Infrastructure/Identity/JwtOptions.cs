using System.Text;

namespace Fooda.Infrastructure.Identity;

/// <summary>JWT signing configuration, bound from the "Jwt" section of appsettings.</summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;

    public string Issuer { get; set; } = "Fooda";

    public string Audience { get; set; } = "FoodaClient";

    public int ExpiryMinutes { get; set; } = 60 * 24 * 7;

    /// <summary>HMAC-SHA256 signing needs a key of at least 256 bits.</summary>
    public void EnsureValidSecret()
    {
        if (string.IsNullOrWhiteSpace(Secret) || Encoding.UTF8.GetByteCount(Secret) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Secret is missing or shorter than 32 bytes. Set it with "
                + "`dotnet user-secrets set Jwt:Secret <value>` or the Jwt__Secret environment variable.");
        }
    }
}
