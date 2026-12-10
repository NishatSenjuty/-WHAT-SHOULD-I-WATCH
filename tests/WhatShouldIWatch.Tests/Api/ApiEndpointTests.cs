using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace WhatShouldIWatch.Tests.Api;

public class ApiEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Health_reports_database_and_tmdb_status_in_the_response_envelope()
    {
        factory.Tmdb.IsConfigured = true;
        factory.Tmdb.Reachable = true;
        var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>("/api/health");

        Assert.True(json.GetProperty("success").GetBoolean());
        var data = json.GetProperty("data");
        Assert.Equal("ok", data.GetProperty("database").GetString());
        Assert.Equal("ok", data.GetProperty("tmdb").GetString());
        Assert.Equal("ok", data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Health_shows_tmdb_not_configured_without_failing()
    {
        factory.Tmdb.IsConfigured = false;
        var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>("/api/health");

        Assert.Equal("not_configured", json.GetProperty("data").GetProperty("tmdb").GetString());
        Assert.Equal("degraded", json.GetProperty("data").GetProperty("status").GetString());
        factory.Tmdb.IsConfigured = true;
    }

    [Fact]
    public async Task Lookups_return_seeded_languages_including_bengali()
    {
        var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>("/api/lookups");

        var languages = json.GetProperty("data").GetProperty("languages").EnumerateArray()
            .Select(l => l.GetProperty("code").GetString()).ToList();
        Assert.Contains("bn", languages);
        Assert.Contains("ko", languages);
        Assert.True(json.GetProperty("data").GetProperty("genres").GetArrayLength() > 20);
    }

    [Fact]
    public async Task Unknown_routes_return_404()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/api/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
