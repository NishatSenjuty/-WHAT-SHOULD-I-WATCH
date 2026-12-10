using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhatShouldIWatch.Application.Common;
using WhatShouldIWatch.Application.DTOs.Lookups;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Domain.Enums;
using WhatShouldIWatch.Infrastructure.Tmdb.Dtos;

namespace WhatShouldIWatch.Infrastructure.Tmdb;

/// <summary>
/// Typed TMDB client. All GETs go through <see cref="GetCachedAsync{T}"/> so caching, error mapping and
/// logging live in one place. Phase 2 adds the content endpoints on top of the same helper.
/// </summary>
public sealed class TmdbClient(
    HttpClient http,
    IOptions<TmdbOptions> options,
    ICacheService cache,
    ILogger<TmdbClient> logger) : ITmdbClient
{
    private const string Service = "TMDB";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly TmdbOptions _options = options.Value;

    public bool IsConfigured => _options.HasCredentials;

    public async Task<bool> PingAsync(CancellationToken ct = default)
    {
        EnsureConfigured();
        // Not cached: a health check must hit TMDB.
        var config = await SendAsync<TmdbConfigurationResponse>("configuration", ct);
        return config?.Images is not null;
    }

    public async Task<IReadOnlyList<GenreDto>> GetGenresAsync(MediaType mediaType, CancellationToken ct = default)
    {
        var path = mediaType == MediaType.Movie ? "genre/movie/list" : "genre/tv/list";
        var response = await GetCachedAsync<TmdbGenreListResponse>(path, TimeSpan.FromDays(7), ct);
        return (response.Genres ?? [])
            .Where(g => g.Id > 0 && !string.IsNullOrWhiteSpace(g.Name))
            .Select(g => new GenreDto(g.Id, g.Name!, mediaType == MediaType.Movie, mediaType == MediaType.Tv))
            .ToList();
    }

    /// <summary>Builds a stable path with the language parameter and sorted query values.</summary>
    internal string BuildPath(string path, IDictionary<string, string?>? query = null, string? language = null)
    {
        var values = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["language"] = language ?? _options.DefaultLanguage,
        };
        if (query is not null)
        {
            foreach (var (k, v) in query)
            {
                if (!string.IsNullOrWhiteSpace(v)) values[k] = v;
            }
        }
        var qs = string.Join('&', values.Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));
        return $"{path.TrimStart('/')}?{qs}";
    }

    private Task<T> GetCachedAsync<T>(string path, TimeSpan lifetime, CancellationToken ct,
        IDictionary<string, string?>? query = null, string? language = null) where T : class, new()
    {
        EnsureConfigured();
        var full = BuildPath(path, query, language);
        return cache.GetOrCreateAsync($"tmdb:{full}", lifetime,
            async token => await SendAsync<T>(full, token) ?? new T(), persist: true, ct);
    }

    private async Task<T?> SendAsync<T>(string relativeUrl, CancellationToken ct) where T : class
    {
        HttpResponseMessage response;
        try
        {
            response = await http.GetAsync(relativeUrl, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            logger.LogError(ex, "TMDB request to {Path} failed", Redact(relativeUrl));
            throw new ExternalServiceException(Service, "The movie database is not reachable right now.");
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<T>(Json, ct);
            }

            var error = await TryReadErrorAsync(response, ct);
            logger.LogWarning("TMDB {Path} returned {Status}: {Message}", Redact(relativeUrl), (int)response.StatusCode, error);

            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            var message = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "TMDB rejected the configured credentials.",
                HttpStatusCode.TooManyRequests => "TMDB is rate limiting requests. Try again shortly.",
                _ => "TMDB returned an error.",
            };
            throw new ExternalServiceException(Service, message, (int)response.StatusCode);
        }
    }

    private static async Task<string?> TryReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<TmdbErrorResponse>(Json, ct);
            return body?.StatusMessage;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private void EnsureConfigured()
    {
        if (!IsConfigured)
        {
            throw new ExternalServiceException(Service, "TMDB credentials are not configured. Set Tmdb:ReadAccessToken in user-secrets.");
        }
    }

    // Never write the v3 api_key into logs.
    private static string Redact(string url)
    {
        var i = url.IndexOf("api_key=", StringComparison.OrdinalIgnoreCase);
        return i < 0 ? url : url[..i] + "api_key=***";
    }
}
