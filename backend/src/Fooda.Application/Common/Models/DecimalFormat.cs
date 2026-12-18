using System.Globalization;

namespace Fooda.Application.Common.Models;

/// <summary>
/// Formats money/rating decimals as fixed-precision strings, mirroring Laravel's
/// `number_format()` calls and `decimal:n` Eloquent casts so the JSON payload shape the
/// Flutter app already parses (e.g. `"price": "5.99"`) does not change.
/// </summary>
public static class DecimalFormat
{
    public static string Money(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);

    public static string Rating(decimal value) => value.ToString("F1", CultureInfo.InvariantCulture);
}
