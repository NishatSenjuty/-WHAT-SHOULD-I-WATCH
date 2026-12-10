namespace WhatShouldIWatch.Infrastructure.Tmdb;

/// <summary>Bound from the "Tmdb" configuration section. Put credentials in user-secrets, never in appsettings.json.</summary>
public sealed class TmdbOptions
{
    public const string SectionName = "Tmdb";

    public string BaseUrl { get; set; } = "https://api.themoviedb.org/3/";
    public string ImageBaseUrl { get; set; } = "https://image.tmdb.org/t/p/";
    /// <summary>TMDB v4 "API Read Access Token" (preferred). Sent as a Bearer header.</summary>
    public string? ReadAccessToken { get; set; }
    /// <summary>TMDB v3 API key, used only when no read access token is set.</summary>
    public string? ApiKey { get; set; }
    public string DefaultLanguage { get; set; } = "en-US";
    /// <summary>ISO 3166-1 country for streaming availability when a user hasn't chosen one.</summary>
    public string DefaultRegion { get; set; } = "BD";
    /// <summary>Outbound cap; TMDB's published soft limit is roughly 40 requests per second.</summary>
    public int MaxRequestsPerSecond { get; set; } = 20;
    public int TimeoutSeconds { get; set; } = 10;

    public bool HasCredentials => !string.IsNullOrWhiteSpace(ReadAccessToken) || !string.IsNullOrWhiteSpace(ApiKey);
}
