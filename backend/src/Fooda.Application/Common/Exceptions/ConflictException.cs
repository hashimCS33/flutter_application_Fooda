namespace Fooda.Application.Common.Exceptions;

/// <summary>Thrown when a uniqueness constraint (e.g. duplicate email) is violated.</summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
