using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WhatShouldIWatch.Application.Services;

namespace WhatShouldIWatch.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<ILookupService, LookupService>();
        services.AddScoped<IHealthService, HealthService>();
        return services;
    }
}
