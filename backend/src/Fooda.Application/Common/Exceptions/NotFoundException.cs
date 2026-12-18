namespace Fooda.Application.Common.Exceptions;

/// <summary>Thrown when a requested aggregate does not exist (or does not belong to the caller).</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string entityName, object key)
        : base($"Entity \"{entityName}\" ({key}) was not found.")
    {
    }
}
