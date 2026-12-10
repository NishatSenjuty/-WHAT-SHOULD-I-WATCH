using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Application.Interfaces.Persistence;
using WhatShouldIWatch.Infrastructure.Caching;
using WhatShouldIWatch.Infrastructure.Identity;
using WhatShouldIWatch.Infrastructure.Persistence;
using WhatShouldIWatch.Infrastructure.Persistence.Repositories;
using WhatShouldIWatch.Infrastructure.Services;
using WhatShouldIWatch.Infrastructure.Tmdb;

namespace WhatShouldIWatch.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUserService>();
        services.AddMemoryCache();

        // Database
        services.AddScoped<AuditInterceptor>();
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(maxRetryCount: 3);
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            });
            options.AddInterceptors(sp.GetRequiredService<AuditInterceptor>());
        });
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICacheService, HybridCacheService>();

        // Identity (endpoints arrive in Phase 5; the schema and stores exist from Phase 1)
        services.AddIdentity<ApplicationUser, IdentityRole>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        // TMDB
        services.AddOptions<TmdbOptions>().Bind(configuration.GetSection(TmdbOptions.SectionName));
        services.AddSingleton<TmdbRateLimiter>();
        services.AddTransient<TmdbAuthHandler>();
        services.AddTransient<TmdbRateLimitHandler>();
        var tmdbClient = services.AddHttpClient<ITmdbClient, TmdbClient>((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<TmdbOptions>>().Value;
                client.BaseAddress = new Uri(o.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(Math.Max(o.TimeoutSeconds * 3, 30));
            });
        // Outer to inner: resilience (retries, timeouts) -> credentials -> rate limit, so every retry is also rate limited.
        tmdbClient.AddStandardResilienceHandler(o =>
            {
                // Retries 5xx, 408, 429 and timeouts with jittered backoff; honors Retry-After on 429.
                o.Retry.MaxRetryAttempts = 3;
                o.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);
            });
        tmdbClient
            .AddHttpMessageHandler<TmdbAuthHandler>()
            .AddHttpMessageHandler<TmdbRateLimitHandler>();

        return services;
    }
}
