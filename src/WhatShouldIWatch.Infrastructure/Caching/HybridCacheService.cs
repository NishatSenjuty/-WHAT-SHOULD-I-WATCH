using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Domain.Entities;
using WhatShouldIWatch.Infrastructure.Persistence;

namespace WhatShouldIWatch.Infrastructure.Caching;

/// <summary>
/// Cache-aside over two levels: IMemoryCache, then the ApiCache table (survives restarts).
/// A per-key lock stops concurrent requests from calling the source at the same time, and when the
/// source fails a stale database copy is served if one exists.
/// </summary>
public sealed class HybridCacheService(
    IMemoryCache memory,
    AppDbContext db,
    IDateTimeProvider clock,
    ILogger<HybridCacheService> logger) : ICacheService
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Locks = new();
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<T> GetOrCreateAsync<T>(
        string key, TimeSpan lifetime, Func<CancellationToken, Task<T>> factory, bool persist = true, CancellationToken ct = default)
    {
        if (memory.TryGetValue(key, out T? cached) && cached is not null) return cached;

        var gate = Locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(ct);
        try
        {
            if (memory.TryGetValue(key, out cached) && cached is not null) return cached;

            ApiCacheEntry? row = null;
            if (persist)
            {
                row = await TryReadRowAsync(key, ct);
                if (row is not null && row.ExpiresAt > clock.UtcNow)
                {
                    var fromDb = JsonSerializer.Deserialize<T>(row.ResponseJson, Json);
                    if (fromDb is not null)
                    {
                        memory.Set(key, fromDb, row.ExpiresAt - clock.UtcNow);
                        return fromDb;
                    }
                }
            }

            T value;
            try
            {
                value = await factory(ct);
            }
            catch (Exception ex) when (row is not null && ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Source failed for {CacheKey}; serving stale cache from {CreatedAt}", key, row.CreatedAt);
                var stale = JsonSerializer.Deserialize<T>(row.ResponseJson, Json);
                if (stale is null) throw;
                memory.Set(key, stale, TimeSpan.FromMinutes(1));
                return stale;
            }

            memory.Set(key, value, lifetime);
            if (persist) await TryWriteRowAsync(key, value, lifetime, ct);
            return value;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        memory.Remove(key);
        await db.ApiCache.Where(x => x.CacheKey == key).ExecuteDeleteAsync(ct);
    }

    private async Task<ApiCacheEntry?> TryReadRowAsync(string key, CancellationToken ct)
    {
        try
        {
            return await db.ApiCache.AsNoTracking().FirstOrDefaultAsync(x => x.CacheKey == key, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "ApiCache read failed for {CacheKey}", key);
            return null; // the database being down must not stop TMDB content from loading
        }
    }

    private async Task TryWriteRowAsync<T>(string key, T value, TimeSpan lifetime, CancellationToken ct)
    {
        try
        {
            var now = clock.UtcNow;
            var json = JsonSerializer.Serialize(value, Json);
            var existing = await db.ApiCache.FirstOrDefaultAsync(x => x.CacheKey == key, ct);
            if (existing is null)
            {
                db.ApiCache.Add(new ApiCacheEntry { CacheKey = key, ResponseJson = json, CreatedAt = now, ExpiresAt = now + lifetime });
            }
            else
            {
                existing.ResponseJson = json;
                existing.CreatedAt = now;
                existing.ExpiresAt = now + lifetime;
            }
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "ApiCache write failed for {CacheKey}", key);
        }
    }
}
