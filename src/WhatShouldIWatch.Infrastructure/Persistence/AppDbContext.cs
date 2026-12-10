using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WhatShouldIWatch.Domain.Entities;
using WhatShouldIWatch.Infrastructure.Identity;

namespace WhatShouldIWatch.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    // Content metadata
    public DbSet<Content> Content => Set<Content>();
    public DbSet<ContentType> ContentTypes => Set<ContentType>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<ContentGenre> ContentGenres => Set<ContentGenre>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<ContentCountry> ContentCountries => Set<ContentCountry>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<ContentCast> ContentCast => Set<ContentCast>();
    public DbSet<ContentCrew> ContentCrew => Set<ContentCrew>();
    public DbSet<ProductionCompany> ProductionCompanies => Set<ProductionCompany>();
    public DbSet<ContentProductionCompany> ContentProductionCompanies => Set<ContentProductionCompany>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();

    // Users
    public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
    public DbSet<UserFavoriteGenre> UserFavoriteGenres => Set<UserFavoriteGenre>();
    public DbSet<UserFavoriteLanguage> UserFavoriteLanguages => Set<UserFavoriteLanguage>();
    public DbSet<UserFavoriteCountry> UserFavoriteCountries => Set<UserFavoriteCountry>();
    public DbSet<NotificationPreferences> NotificationPreferences => Set<NotificationPreferences>();

    // Personal library
    public DbSet<UserLibraryEntry> UserLibrary => Set<UserLibraryEntry>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();
    public DbSet<UserExcludedContent> UserExcludedContent => Set<UserExcludedContent>();
    public DbSet<UserRating> UserRatings => Set<UserRating>();
    public DbSet<UserReview> UserReviews => Set<UserReview>();
    public DbSet<UserCollection> UserCollections => Set<UserCollection>();
    public DbSet<UserCollectionItem> UserCollectionItems => Set<UserCollectionItem>();
    public DbSet<UserWatchHistory> UserWatchHistory => Set<UserWatchHistory>();
    public DbSet<UserEpisodeProgress> UserEpisodeProgress => Set<UserEpisodeProgress>();
    public DbSet<UserRecommendation> UserRecommendations => Set<UserRecommendation>();

    // Franchises and supporting data
    public DbSet<Franchise> Franchises => Set<Franchise>();
    public DbSet<FranchiseContent> FranchiseContent => Set<FranchiseContent>();
    public DbSet<FranchiseWatchOrder> FranchiseWatchOrders => Set<FranchiseWatchOrder>();
    public DbSet<SearchHistory> SearchHistory => Set<SearchHistory>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();
    public DbSet<ApiCacheEntry> ApiCache => Set<ApiCacheEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // All timestamps are stored and read back as UTC.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
        configurationBuilder.Properties<decimal>().HavePrecision(9, 3);
    }

    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    private sealed class NullableUtcDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
        v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v : v.Value.ToUniversalTime()) : v,
        v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);
}
