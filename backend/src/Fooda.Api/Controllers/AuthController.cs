using Fooda.Api.Common;
using Fooda.Api.Contracts;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Features.Auth.Commands.Login;
using Fooda.Application.Features.Auth.Commands.Logout;
using Fooda.Application.Features.Auth.Commands.Register;
using Fooda.Application.Features.Auth.Commands.UpdateProfile;
using Fooda.Application.Features.Auth.Queries.GetProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Register(
        [FromForm] RegisterFormRequest request,
        CancellationToken cancellationToken)
    {
        var uploadedImage = request.Image is not null ? new FormFileUploadedFile(request.Image) : null;

        var result = await _mediator.Send(
            new RegisterCommand(request.Name, request.Email, request.Phone, request.Password, uploadedImage),
            cancellationToken);

        return ApiResponse.Success(result, "Registered successfully.", StatusCodes.Status201Created);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest? request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new LoginCommand(request?.Email ?? string.Empty, request?.Password ?? string.Empty), cancellationToken);

        return ApiResponse.Success(result, "Logged in successfully.");
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await _mediator.Send(new LogoutCommand(), cancellationToken);

        return ApiResponse.Success(message: "Logged out successfully.");
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProfileQuery(), cancellationToken);

        return ApiResponse.Success(result, "Profile fetched successfully.");
    }

    [HttpPost("update-profile")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateProfile(
        [FromForm] UpdateProfileFormRequest request,
        CancellationToken cancellationToken)
    {
        var uploadedImage = request.Image is not null ? new FormFileUploadedFile(request.Image) : null;

        var result = await _mediator.Send(
            new UpdateProfileCommand(
                request.Name, request.Email, request.Phone, request.Address,
                request.Visa, uploadedImage, request.RemoveImage),
            cancellationToken);

        return ApiResponse.Success(result, "Profile updated successfully.");
    }
}