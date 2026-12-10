using WhatShouldIWatch.Application.DTOs.Lookups;
using WhatShouldIWatch.Domain.Enums;

namespace WhatShouldIWatch.Application.Interfaces.External;

/// <summary>TMDB access. Phase 1 covers connectivity and reference data; Phase 2 adds content endpoints.</summary>
public interface ITmdbClient
{
    /// <summary>True when the client has credentials configured.</summary>
    bool IsConfigured { get; }

    /// <summary>Calls TMDB's configuration endpoint to confirm the credentials work.</summary>
    Task<bool> PingAsync(CancellationToken ct = default);

    Task<IReadOnlyList<GenreDto>> GetGenresAsync(MediaType mediaType, CancellationToken ct = default);
}

/// <summary>Two-level cache (memory, then the ApiCache table).</summary>
public interface ICacheService
{
    /// <param name="persist">False keeps the value in memory only (use for data already in SQL).</param>
    Task<T> GetOrCreateAsync<T>(string key, TimeSpan lifetime, Func<CancellationToken, Task<T>> factory, bool persist = true, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
}

public interface ICurrentUser
{
    string? UserId { get; }
    bool IsAuthenticated { get; }
}

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
