using Fooda.Application.Common.Exceptions;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IFileStorageService _fileStorage;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IFileStorageService fileStorage)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _fileStorage = fileStorage;
    }

    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AuthenticationException("Invalid email or password.");
        }

        var token = _tokenGenerator.GenerateToken(user);

        return new AuthResult(user.ToDto(_fileStorage), token);
    }
}
