using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Common;

/// <summary>
/// Builds the standard `{status, message, data}` envelope used by every endpoint except Cart,
/// mirroring the Laravel `ApiResponse` trait (`App\Traits\ApiResponse`) exactly.
/// </summary>
public static class ApiResponse
{
    public static IActionResult Success(object? data = null, string message = "Success", int statusCode = StatusCodes.Status200OK)
    {
        return new ObjectResult(new { status = true, message, data }) { StatusCode = statusCode };
    }

    public static IActionResult Error(string message = "Something went wrong", object? data = null, int statusCode = StatusCodes.Status400BadRequest)
    {
        return new ObjectResult(new { status = false, message, data }) { StatusCode = statusCode };
    }

    /// <summary>
    /// Builds the bespoke `{code, message, data}` envelope used only by `CartController::add`
    /// and `CartController::index` in the original Laravel code (not the standard envelope above).
    /// </summary>
    public static IActionResult Raw(int code, string message, object? data = null, int statusCode = StatusCodes.Status200OK)
    {
        return new ObjectResult(new { code, message, data }) { StatusCode = statusCode };
    }
}
