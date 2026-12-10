using Microsoft.EntityFrameworkCore;
using WhatShouldIWatch.Infrastructure.Persistence;

namespace WhatShouldIWatch.API.Extensions;

public static class DatabaseStartupExtensions
{
    /// <summary>
    /// Applies pending migrations when Database:MigrateOnStartup is true (default in Development).
    /// If SQL Server is unreachable the API still starts, and /api/health reports the database as down.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Database:MigrateOnStartup", false)) return;

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        try
        {
            if (db.Database.IsRelational() && db.Database.GetMigrations().Any())
                await db.Database.MigrateAsync();
            else
                await db.Database.EnsureCreatedAsync();
            app.Logger.LogInformation("Database is up to date");
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "Database migration failed. Check ConnectionStrings:Default.");
        }
    }
}
