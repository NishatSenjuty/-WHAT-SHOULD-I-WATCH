using WhatShouldIWatch.Domain.Common;
using WhatShouldIWatch.Domain.Enums;

namespace WhatShouldIWatch.Domain.Entities;

/// <summary>One row per user (1:1 with the Identity user).</summary>
public class UserPreferences : IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public ThemePreference Theme { get; set; } = ThemePreference.Dark;
    public int? DefaultLanguageId { get; set; }
    public Language? DefaultLanguage { get; set; }
    public int? DefaultContentTypeId { get; set; }
    public ContentType? DefaultContentType { get; set; }
    public SortPreference DefaultSort { get; set; } = SortPreference.Popularity;
    public decimal? MinRating { get; set; }
    /// <summary>ISO 3166-1 country used for streaming availability.</summary>
    public string? Region { get; set; }
    public bool SpoilerFreeMode { get; set; }
    /// <summary>Ordered list of enabled home section keys, as JSON.</summary>
    public string? HomeSectionsJson { get; set; }
    public bool ProfileIsPublic { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class UserFavoriteGenre : IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public int Weight { get; set; } = 1;
}

public class UserFavoriteLanguage : IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int LanguageId { get; set; }
    public Language? Language { get; set; }
    public int Weight { get; set; } = 1;
}

public class UserFavoriteCountry : IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country? Country { get; set; }
}

public class NotificationPreferences : IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public bool NewEpisodes { get; set; } = true;
    public bool NewSeasons { get; set; } = true;
    public bool UpcomingReleases { get; set; } = true;
    public bool Recommendations { get; set; }
    public bool WatchlistReminders { get; set; }
    public int MaxPerDay { get; set; } = 5;
}
