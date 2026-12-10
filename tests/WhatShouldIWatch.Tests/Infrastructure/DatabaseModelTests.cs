using Microsoft.EntityFrameworkCore;
using WhatShouldIWatch.Domain.Entities;
using WhatShouldIWatch.Domain.Enums;
using WhatShouldIWatch.Infrastructure.Identity;

namespace WhatShouldIWatch.Tests.Infrastructure;

public class DatabaseModelTests
{
    private static async Task<(string userId, int contentId)> SeedUserAndContentAsync(TestDb db)
    {
        await using var ctx = db.Create();
        var user = new ApplicationUser { UserName = "jerry@example.test", Email = "jerry@example.test", DisplayName = "Jerry" };
        ctx.Users.Add(user);
        var content = new Content { TmdbId = 1396, MediaType = MediaType.Tv, ContentTypeId = 2, Title = "Breaking Bad" };
        ctx.Content.Add(content);
        await ctx.SaveChangesAsync();
        return (user.Id, content.Id);
    }

    [Fact]
    public async Task Seed_data_contains_spec_languages_and_tmdb_genres()
    {
        using var db = new TestDb();
        await using var ctx = db.Create();

        var codes = await ctx.Languages.Select(l => l.IsoCode).ToListAsync();
        Assert.Superset(new HashSet<string> { "bn", "en", "hi", "ko", "ja", "zh", "ta", "te", "ml", "es", "fr", "de" }, codes.ToHashSet());

        var thriller = await ctx.Genres.SingleAsync(g => g.TmdbGenreId == 53);
        Assert.Equal("Thriller", thriller.Name);
        Assert.Equal(9, await ctx.ContentTypes.CountAsync());
    }

    [Fact]
    public async Task Same_tmdb_title_cannot_be_stored_twice()
    {
        using var db = new TestDb();
        await SeedUserAndContentAsync(db);
        await using var ctx = db.Create();
        ctx.Content.Add(new Content { TmdbId = 1396, MediaType = MediaType.Tv, ContentTypeId = 2, Title = "Duplicate" });
        await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
    }

    [Fact]
    public async Task Same_tmdb_id_is_allowed_for_a_movie_and_a_show()
    {
        using var db = new TestDb();
        await SeedUserAndContentAsync(db);
        await using var ctx = db.Create();
        ctx.Content.Add(new Content { TmdbId = 1396, MediaType = MediaType.Movie, ContentTypeId = 1, Title = "Some movie" });
        await ctx.SaveChangesAsync();
        Assert.Equal(2, await ctx.Content.CountAsync(c => c.TmdbId == 1396));
    }

    [Fact]
    public async Task Library_rejects_duplicate_entries_for_the_same_user_and_title()
    {
        using var db = new TestDb();
        var (userId, contentId) = await SeedUserAndContentAsync(db);
        await using var ctx = db.Create();
        ctx.UserLibrary.Add(new UserLibraryEntry { UserId = userId, ContentId = contentId });
        await ctx.SaveChangesAsync();
        ctx.UserLibrary.Add(new UserLibraryEntry { UserId = userId, ContentId = contentId, Status = LibraryStatus.Watching });
        await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
    }

    [Fact]
    public async Task Rating_outside_half_to_ten_is_rejected_by_check_constraint()
    {
        using var db = new TestDb();
        var (userId, contentId) = await SeedUserAndContentAsync(db);
        await using var ctx = db.Create();
        ctx.UserRatings.Add(new UserRating { UserId = userId, ContentId = contentId, Rating = 11m });
        await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
    }

    [Fact]
    public async Task Deleting_a_user_removes_their_personal_data_but_keeps_shared_content()
    {
        using var db = new TestDb();
        var (userId, contentId) = await SeedUserAndContentAsync(db);
        await using (var ctx = db.Create())
        {
            ctx.UserLibrary.Add(new UserLibraryEntry { UserId = userId, ContentId = contentId });
            var collection = new UserCollection { UserId = userId, Name = "Weekend Watchlist" };
            collection.Items.Add(new UserCollectionItem { ContentId = contentId });
            ctx.UserCollections.Add(collection);
            await ctx.SaveChangesAsync();
        }

        await using (var ctx = db.Create())
        {
            ctx.Users.Remove(await ctx.Users.SingleAsync(u => u.Id == userId));
            await ctx.SaveChangesAsync();
        }

        await using (var ctx = db.Create())
        {
            Assert.Equal(0, await ctx.UserLibrary.CountAsync());
            Assert.Equal(0, await ctx.UserCollections.CountAsync());
            Assert.Equal(0, await ctx.UserCollectionItems.CountAsync());
            Assert.Equal(1, await ctx.Content.CountAsync());
        }
    }

    [Fact]
    public async Task Audit_timestamps_are_set_in_utc_on_insert_and_update()
    {
        var clock = new FixedClock(new DateTime(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc));
        using var db = new TestDb(clock);
        int id;
        await using (var ctx = db.Create())
        {
            var c = new Content { TmdbId = 550, MediaType = MediaType.Movie, ContentTypeId = 1, Title = "Fight Club" };
            ctx.Content.Add(c);
            await ctx.SaveChangesAsync();
            id = c.Id;
        }

        clock.UtcNow = clock.UtcNow.AddHours(2);
        await using (var ctx = db.Create())
        {
            var c = await ctx.Content.SingleAsync(x => x.Id == id);
            c.Title = "Fight Club (1999)";
            await ctx.SaveChangesAsync();
        }

        await using (var ctx = db.Create())
        {
            var c = await ctx.Content.AsNoTracking().SingleAsync(x => x.Id == id);
            Assert.Equal(new DateTime(2026, 12, 10, 8, 0, 0), c.CreatedAt);
            Assert.Equal(DateTimeKind.Utc, c.CreatedAt.Kind);
            Assert.Equal(new DateTime(2026, 12, 10, 10, 0, 0), c.UpdatedAt);
        }
    }

    [Fact]
    public async Task Episode_progress_is_unique_per_user_and_episode()
    {
        using var db = new TestDb();
        var (userId, contentId) = await SeedUserAndContentAsync(db);
        await using var ctx = db.Create();
        var season = new Season { ContentId = contentId, SeasonNumber = 1, EpisodeCount = 7 };
        season.Episodes.Add(new Episode { EpisodeNumber = 1, TmdbEpisodeId = 62085, Name = "Pilot" });
        ctx.Seasons.Add(season);
        await ctx.SaveChangesAsync();
        var episodeId = season.Episodes.Single().Id;

        ctx.UserEpisodeProgress.Add(new UserEpisodeProgress { UserId = userId, EpisodeId = episodeId, ContentId = contentId });
        await ctx.SaveChangesAsync();
        ctx.UserEpisodeProgress.Add(new UserEpisodeProgress { UserId = userId, EpisodeId = episodeId, ContentId = contentId });
        await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
    }
}
