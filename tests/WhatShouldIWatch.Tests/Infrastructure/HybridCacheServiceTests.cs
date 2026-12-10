using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using WhatShouldIWatch.Infrastructure.Caching;

namespace WhatShouldIWatch.Tests.Infrastructure;

public class HybridCacheServiceTests
{
    private sealed record Payload(string Value);

    [Fact]
    public async Task Second_call_is_served_from_cache_without_calling_the_source()
    {
        using var db = new TestDb();
        await using var ctx = db.Create();
        var cache = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), ctx, db.Clock, NullLogger<HybridCacheService>.Instance);
        var calls = 0;

        Task<Payload> Source(CancellationToken _) { calls++; return Task.FromResult(new Payload("trending")); }

        var a = await cache.GetOrCreateAsync("k", TimeSpan.FromHours(1), Source);
        var b = await cache.GetOrCreateAsync("k", TimeSpan.FromHours(1), Source);

        Assert.Equal("trending", b.Value);
        Assert.Equal(a, b);
        Assert.Equal(1, calls);
        Assert.Equal(1, await ctx.ApiCache.CountAsync(x => x.CacheKey == "k"));
    }

    [Fact]
    public async Task Database_copy_survives_a_restart_of_the_memory_cache()
    {
        using var db = new TestDb();
        await using (var ctx = db.Create())
        {
            var cache = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), ctx, db.Clock, NullLogger<HybridCacheService>.Instance);
            await cache.GetOrCreateAsync("k", TimeSpan.FromHours(1), _ => Task.FromResult(new Payload("first")));
        }

        await using (var ctx = db.Create())
        {
            var fresh = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), ctx, db.Clock, NullLogger<HybridCacheService>.Instance);
            var value = await fresh.GetOrCreateAsync<Payload>("k", TimeSpan.FromHours(1),
                _ => throw new InvalidOperationException("source should not be called"));
            Assert.Equal("first", value.Value);
        }
    }

    [Fact]
    public async Task Stale_copy_is_served_when_the_source_fails()
    {
        var clock = new FixedClock(new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc));
        using var db = new TestDb(clock);
        await using (var ctx = db.Create())
        {
            var cache = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), ctx, clock, NullLogger<HybridCacheService>.Instance);
            await cache.GetOrCreateAsync("k", TimeSpan.FromMinutes(5), _ => Task.FromResult(new Payload("old")));
        }

        clock.UtcNow = clock.UtcNow.AddHours(1); // entry is now expired
        await using (var ctx = db.Create())
        {
            var cache = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), ctx, clock, NullLogger<HybridCacheService>.Instance);
            var value = await cache.GetOrCreateAsync<Payload>("k", TimeSpan.FromMinutes(5),
                _ => throw new HttpRequestException("TMDB down"));
            Assert.Equal("old", value.Value);
        }
    }

    [Fact]
    public async Task Memory_only_values_are_not_written_to_the_database()
    {
        using var db = new TestDb();
        await using var ctx = db.Create();
        var cache = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), ctx, db.Clock, NullLogger<HybridCacheService>.Instance);
        await cache.GetOrCreateAsync("lookups", TimeSpan.FromHours(1), _ => Task.FromResult(new Payload("x")), persist: false);
        Assert.Equal(0, await ctx.ApiCache.CountAsync());
    }
}
