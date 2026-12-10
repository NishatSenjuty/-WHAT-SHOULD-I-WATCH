using System.Net;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WhatShouldIWatch.Application.Common;
using WhatShouldIWatch.Domain.Enums;
using WhatShouldIWatch.Infrastructure.Caching;
using WhatShouldIWatch.Infrastructure.Tmdb;

namespace WhatShouldIWatch.Tests.Infrastructure;

public class TmdbClientTests
{
    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(respond(request));
        }
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static (TmdbClient client, StubHandler stub, TestDb db) Create(Func<HttpRequestMessage, HttpResponseMessage> respond, TmdbOptions? options = null)
    {
        var o = Options.Create(options ?? new TmdbOptions { ReadAccessToken = "test-token" });
        var stub = new StubHandler(respond);
        var auth = new TmdbAuthHandler(o) { InnerHandler = stub };
        var http = new HttpClient(auth) { BaseAddress = new Uri(o.Value.BaseUrl) };
        var db = new TestDb();
        var cache = new HybridCacheService(new MemoryCache(new MemoryCacheOptions()), db.Create(), db.Clock, NullLogger<HybridCacheService>.Instance);
        return (new TmdbClient(http, o, cache, NullLogger<TmdbClient>.Instance), stub, db);
    }

    [Fact]
    public async Task Genres_are_mapped_and_missing_fields_are_skipped()
    {
        var (client, stub, db) = Create(_ => Json(HttpStatusCode.OK,
            """{"genres":[{"id":18,"name":"Drama"},{"id":0,"name":"bad"},{"id":35}]}"""));
        using var _ = db;

        var genres = await client.GetGenresAsync(MediaType.Movie);

        var only = Assert.Single(genres);
        Assert.Equal(18, only.Id);
        Assert.Equal("Drama", only.Name);
        Assert.True(only.Movies);
        Assert.Equal("Bearer", stub.Requests[0].Headers.Authorization?.Scheme);
        Assert.Contains("language=en-US", stub.Requests[0].RequestUri!.Query);
    }

    [Fact]
    public async Task Repeated_requests_hit_tmdb_once()
    {
        var (client, stub, db) = Create(_ => Json(HttpStatusCode.OK, """{"genres":[{"id":18,"name":"Drama"}]}"""));
        using var _ = db;

        await client.GetGenresAsync(MediaType.Tv);
        await client.GetGenresAsync(MediaType.Tv);

        Assert.Single(stub.Requests);
    }

    [Fact]
    public async Task Rejected_credentials_become_an_external_service_error()
    {
        var (client, _, db) = Create(_ => Json(HttpStatusCode.Unauthorized, """{"status_code":7,"status_message":"Invalid API key"}"""));
        using var __ = db;

        var ex = await Assert.ThrowsAsync<ExternalServiceException>(() => client.GetGenresAsync(MediaType.Movie));
        Assert.Equal(401, ex.StatusCode);
    }

    [Fact]
    public async Task Missing_credentials_fail_fast_without_calling_tmdb()
    {
        var (client, stub, db) = Create(_ => Json(HttpStatusCode.OK, "{}"), new TmdbOptions());
        using var _ = db;

        Assert.False(client.IsConfigured);
        await Assert.ThrowsAsync<ExternalServiceException>(() => client.GetGenresAsync(MediaType.Movie));
        Assert.Empty(stub.Requests);
    }

    [Fact]
    public async Task V3_api_key_is_sent_as_query_value_when_no_token_is_set()
    {
        var (client, stub, db) = Create(_ => Json(HttpStatusCode.OK, """{"images":{"secure_base_url":"https://image.tmdb.org/t/p/"}}"""),
            new TmdbOptions { ApiKey = "abc123" });
        using var _ = db;

        Assert.True(await client.PingAsync());
        Assert.Contains("api_key=abc123", stub.Requests[0].RequestUri!.Query);
        Assert.Null(stub.Requests[0].Headers.Authorization);
    }
}
