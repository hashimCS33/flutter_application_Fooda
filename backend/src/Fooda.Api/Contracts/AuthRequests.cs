using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Fooda.Api.Contracts;

public class RegisterFormRequest
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? Phone { get; set; }
    public string Password { get; set; } = default!;
    public IFormFile? Image { get; set; }
}

public class UpdateProfileFormRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Visa { get; set; }
    public IFormFile? Image { get; set; }

    [FromForm(Name = "remove_image")]
    public bool RemoveImage { get; set; }
}
   
