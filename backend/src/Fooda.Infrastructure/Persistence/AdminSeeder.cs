using Fooda.Application.Common.Interfaces;
using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Fooda.Infrastructure.Persistence;

/// <summary>
/// Gives the database its first admin. Does nothing once any admin exists, so it is safe on every
/// startup and does not undo later role changes.
/// </summary>
public class AdminSeeder
{
    private const int MinimumPasswordLength = 8;

    private readonly FoodaDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AdminSeedOptions _options;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        FoodaDbContext context,
        IPasswordHasher passwordHasher,
        IOptions<AdminSeedOptions> options,
        ILogger<AdminSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Users.AnyAsync(u => u.Role == UserRoles.Admin, cancellationToken))
        {
            return;
        }

        var email = _options.Email?.Trim();
        if (string.IsNullOrEmpty(email))
        {
            _logger.LogWarning("There is no admin account. Set Admin:Email to create or promote one.");
            return;
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (user is null)
        {
            if (_options.Password is not { Length: >= MinimumPasswordLength })
            {
                _logger.LogWarning(
                    "No admin created: no user has the Admin:Email address, and Admin:Password is missing "
                    + "or shorter than {Length} characters.",
                    MinimumPasswordLength);
                return;
            }

            user = new User
            {
                Name = "Admin",
                Email = email,
                PasswordHash = _passwordHasher.Hash(_options.Password),
            };
            _context.Users.Add(user);
        }

        user.Role = UserRoles.Admin;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} is now an admin.", user.Id);
    }
}
