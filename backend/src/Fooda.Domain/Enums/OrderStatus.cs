namespace Fooda.Domain.Enums;

/// <summary>
/// Order lifecycle status. Persisted as lowercase strings to stay compatible with the
/// original API contract (`"status": "pending"`).
/// </summary>
public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Cancelled,
}
