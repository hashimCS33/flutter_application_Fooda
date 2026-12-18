namespace Fooda.Domain.Exceptions;

/// <summary>
/// Thrown when a domain invariant is violated. Framework-independent; the API layer
/// translates this into an appropriate HTTP response.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
