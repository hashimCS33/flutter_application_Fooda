namespace Fooda.Domain.Common;

/// <summary>
/// Base class for all domain entities. Mirrors the auto-incrementing id and
/// created/updated timestamps that every table in the original Laravel schema had.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
