using Microsoft.Extensions.Logging;
using WhatShouldIWatch.Application.DTOs.System;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Application.Interfaces.Persistence;

namespace WhatShouldIWatch.Application.Services;

public interface IHealthService
{
    Task<HealthDto> CheckAsync(CancellationToken ct = default);
}

public sealed class HealthService(
    IUnitOfWork unitOfWork,
    ITmdbClient tmdb,
    IDateTimeProvider clock,
    ILogger<HealthService> logger) : IHealthService
{
    public async Task<HealthDto> CheckAsync(CancellationToken ct = default)
    {
        var database = await SafeAsync("database", () => unitOfWork.CanConnectAsync(ct));
        string tmdbStatus;
        if (!tmdb.IsConfigured) tmdbStatus = "not_configured";
        else tmdbStatus = await SafeAsync("tmdb", () => tmdb.PingAsync(ct));

        var overall = database == "ok" && tmdbStatus == "ok" ? "ok" : "degraded";
        return new HealthDto(overall, database, tmdbStatus, clock.UtcNow);
    }

    private async Task<string> SafeAsync(string name, Func<Task<bool>> probe)
    {
        try
        {
            return await probe() ? "ok" : "down";
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Health probe {Probe} failed", name);
            return "down";
        }
    }
}
