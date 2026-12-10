using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using WhatShouldIWatch.Application.DTOs.Lookups;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Domain.Enums;
using WhatShouldIWatch.Infrastructure.Persistence;

namespace WhatShouldIWatch.Tests.Api;

/// <summary>Runs the real API pipeline against SQLite in memory and a stub TMDB client.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public StubTmdb Tmdb { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", "Server=unused;Database=unused");
        builder.UseSetting("Database:MigrateOnStartup", "false");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>((sp, o) => o.UseSqlite(_connection).AddInterceptors(sp.GetRequiredService<AuditInterceptor>()));
            services.RemoveAll<ITmdbClient>();
            services.AddSingleton<ITmdbClient>(Tmdb);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }

    public sealed class StubTmdb : ITmdbClient
    {
        public bool IsConfigured { get; set; } = true;
        public bool Reachable { get; set; } = true;
        public Task<bool> PingAsync(CancellationToken ct = default) => Task.FromResult(Reachable);
        public Task<IReadOnlyList<GenreDto>> GetGenresAsync(MediaType mediaType, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<GenreDto>>([]);
    }
}
