using System.Net.Http.Headers;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;

namespace WhatShouldIWatch.Infrastructure.Tmdb;

/// <summary>Adds TMDB credentials to each request: Bearer token if set, otherwise the v3 api_key query value.</summary>
public sealed class TmdbAuthHandler(IOptions<TmdbOptions> options) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var o = options.Value;
        if (!string.IsNullOrWhiteSpace(o.ReadAccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", o.ReadAccessToken);
        }
        else if (!string.IsNullOrWhiteSpace(o.ApiKey) && request.RequestUri is not null
                 && !request.RequestUri.Query.Contains("api_key=", StringComparison.Ordinal))
        {
            var uri = request.RequestUri;
            var separator = string.IsNullOrEmpty(uri.Query) ? "?" : "&";
            request.RequestUri = new Uri(uri + separator + "api_key=" + Uri.EscapeDataString(o.ApiKey));
        }
        if (request.Headers.Accept.Count == 0)
        {
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
        return base.SendAsync(request, cancellationToken);
    }
}

/// <summary>Process-wide token bucket so the app never exceeds the configured TMDB request rate.</summary>
public sealed class TmdbRateLimiter : IDisposable
{
    public TmdbRateLimiter(IOptions<TmdbOptions> options)
    {
        var perSecond = Math.Max(1, options.Value.MaxRequestsPerSecond);
        Limiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = perSecond,
            TokensPerPeriod = perSecond,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            QueueLimit = 500,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            AutoReplenishment = true,
        });
    }

    public RateLimiter Limiter { get; }

    public void Dispose() => Limiter.Dispose();
}

public sealed class TmdbRateLimitHandler(TmdbRateLimiter limiter) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var lease = await limiter.Limiter.AcquireAsync(1, cancellationToken);
        if (!lease.IsAcquired)
        {
            return new HttpResponseMessage(System.Net.HttpStatusCode.TooManyRequests) { RequestMessage = request };
        }
        return await base.SendAsync(request, cancellationToken);
    }
}
