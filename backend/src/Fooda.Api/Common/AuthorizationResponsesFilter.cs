using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Fooda.Api.Common;

/// <summary>Puts the Bearer requirement and the 401/403 responses on protected operations only.</summary>
public class AuthorizationResponsesFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
        var authorize = metadata.OfType<IAuthorizeData>().ToList();

        if (authorize.Count == 0 || metadata.OfType<IAllowAnonymous>().Any())
        {
            return;
        }

        operation.Responses ??= new OpenApiResponses();
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Missing, invalid or expired token." });

        var roles = string.Join(", ", authorize.Select(a => a.Roles).Where(r => !string.IsNullOrEmpty(r)));
        if (roles.Length > 0)
        {
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = $"Requires role: {roles}." });
        }

        operation.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = [],
            },
        ];
    }
}
