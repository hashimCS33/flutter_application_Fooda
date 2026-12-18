namespace Fooda.Application.Common.Exceptions;

/// <summary>Thrown on bad credentials during login (maps to HTTP 401).</summary>
public class AuthenticationException : Exception
{
    public AuthenticationException(string message) : base(message)
    {
    }
}
