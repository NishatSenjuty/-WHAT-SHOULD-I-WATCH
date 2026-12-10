using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace WhatShouldIWatch.API.Extensions;

public static class ServiceCollectionExtensions
{
    public const string ApiRateLimitPolicy = "api";

    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(o =>
            {
                // Model-binding errors use the same ProblemDetails shape as the exception middleware.
                o.InvalidModelStateResponseFactory = ctx =>
                {
                    var problem = new ValidationProblemDetails(ctx.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Validation failed",
                        Instance = ctx.HttpContext.Request.Path,
                    };
                    problem.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
                    return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
                };
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo { Title = "What Should I Watch? API", Version = "v1" });
            var xml = Path.Combine(AppContext.BaseDirectory, "WhatShouldIWatch.API.xml");
            if (File.Exists(xml)) o.IncludeXmlComments(xml);
        });

        // Per-client limit to protect the app (and our TMDB quota) from abuse.
        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.AddPolicy(ApiRateLimitPolicy, http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        });

        return services;
    }

    /// <summary>API clients get 401/403 status codes instead of Identity's default redirect to a login page.</summary>
    public static IServiceCollection ConfigureApiAuthCookie(this IServiceCollection services)
    {
        services.ConfigureApplicationCookie(o =>
        {
            o.Cookie.Name = "wsiw.auth";
            o.Cookie.HttpOnly = true;
            o.Cookie.SameSite = SameSiteMode.Strict;
            o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            o.SlidingExpiration = true;
            o.ExpireTimeSpan = TimeSpan.FromDays(14);
            o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = StatusCodes.Status401Unauthorized; return Task.CompletedTask; };
            o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = StatusCodes.Status403Forbidden; return Task.CompletedTask; };
        });
        return services;
    }
}
