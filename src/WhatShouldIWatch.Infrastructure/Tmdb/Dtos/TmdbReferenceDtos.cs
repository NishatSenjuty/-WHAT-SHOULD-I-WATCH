using System.Text.Json.Serialization;

namespace WhatShouldIWatch.Infrastructure.Tmdb.Dtos;

// Raw TMDB response shapes. Every field is nullable so missing data never throws.

public sealed class TmdbGenreListResponse
{
    [JsonPropertyName("genres")] public List<TmdbGenre>? Genres { get; set; }
}

public sealed class TmdbGenre
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
}

public sealed class TmdbConfigurationResponse
{
    [JsonPropertyName("images")] public TmdbImageConfiguration? Images { get; set; }
}

public sealed class TmdbImageConfiguration
{
    [JsonPropertyName("secure_base_url")] public string? SecureBaseUrl { get; set; }
    [JsonPropertyName("poster_sizes")] public List<string>? PosterSizes { get; set; }
    [JsonPropertyName("backdrop_sizes")] public List<string>? BackdropSizes { get; set; }
}

public sealed class TmdbErrorResponse
{
    [JsonPropertyName("status_code")] public int? StatusCode { get; set; }
    [JsonPropertyName("status_message")] public string? StatusMessage { get; set; }
}
