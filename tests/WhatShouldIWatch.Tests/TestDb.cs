using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Infrastructure.Persistence;

namespace WhatShouldIWatch.Tests;

public sealed class FixedClock(DateTime utcNow) : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = utcNow;
}

/// <summary>In-memory SQLite database built from the real EF model (constraints and seed data included).</summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDb(IDateTimeProvider? clock = null)
    {
        Clock = clock ?? new FixedClock(new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc));
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        using var ctx = Create();
        ctx.Database.EnsureCreated();
    }

    public IDateTimeProvider Clock { get; }

    public AppDbContext Create() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(_connection)
        .AddInterceptors(new AuditInterceptor(Clock))
        .Options);

    public void Dispose() => _connection.Dispose();
}
