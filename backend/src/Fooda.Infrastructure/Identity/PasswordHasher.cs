using Fooda.Application.Common.Interfaces;

namespace Fooda.Infrastructure.Identity;

/// <summary>BCrypt-backed password hasher, replacing Laravel's Hash::make/Hash::check (bcrypt driver).</summary>
public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
