using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;

namespace WebAPI.Helpers.Common
{
    public class PredefinedToken
    {
        private readonly RequestDelegate _next;
        private readonly string _predefinedToken;

        public PredefinedToken(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _predefinedToken = configuration["PredefinedToken"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method == HttpMethods.Options)
            {
                // Allow preflight requests
                context.Response.StatusCode = StatusCodes.Status204NoContent;
                return;
            }

            var endpoint = context.GetEndpoint();
            var path = context.Request.Path.Value;

            // Check if the endpoint is eligible for predefined token validation
            if ((path.StartsWith("/api/Login", StringComparison.OrdinalIgnoreCase) ||
                 path.StartsWith("/api/ReportIncident", StringComparison.OrdinalIgnoreCase)) &&
                endpoint?.Metadata.GetMetadata<AllowAnonymousAttribute>() != null) // Validate only for AllowAnonymous endpoints
            {
                if (!context.Request.Headers.TryGetValue("Authorization", out var token) ||
                    token != $"Bearer {_predefinedToken}")
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Unauthorized - Invalid Token");
                    return;
                }
            }

            await _next(context);
        }
    }
}
