namespace Fooda.Application.Common.Interfaces;

/// <summary>Password hashing port, replacing Laravel's Hash::make/Hash::check.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
