using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatShouldIWatch.Domain.Entities;

namespace WhatShouldIWatch.Infrastructure.Persistence.Seed;

/// <summary>
/// Reference data seeded by migration. Genre ids are TMDB's official genre ids. The language and country
/// lists cover the industries in the spec; Phase 2 adds a sync job that fills in TMDB's full lists.
/// </summary>
public sealed class ContentTypeSeed : IEntityTypeConfiguration<ContentType>
{
    public void Configure(EntityTypeBuilder<ContentType> b) => b.HasData(
        new ContentType { Id = 1, Code = "movie", Name = "Movie" },
        new ContentType { Id = 2, Code = "tv-series", Name = "TV series" },
        new ContentType { Id = 3, Code = "miniseries", Name = "Miniseries" },
        new ContentType { Id = 4, Code = "limited-series", Name = "Limited series" },
        new ContentType { Id = 5, Code = "documentary", Name = "Documentary" },
        new ContentType { Id = 6, Code = "anime", Name = "Anime" },
        new ContentType { Id = 7, Code = "animated-movie", Name = "Animated movie" },
        new ContentType { Id = 8, Code = "animated-series", Name = "Animated series" },
        new ContentType { Id = 9, Code = "tv-special", Name = "TV special" });
}

public sealed class GenreSeed : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> b)
    {
        // (TMDB id, name, movies, tv)
        (int, string, bool, bool)[] genres =
        [
            (28, "Action", true, false), (12, "Adventure", true, false), (16, "Animation", true, true),
            (35, "Comedy", true, true), (80, "Crime", true, true), (99, "Documentary", true, true),
            (18, "Drama", true, true), (10751, "Family", true, true), (14, "Fantasy", true, false),
            (36, "History", true, false), (27, "Horror", true, false), (10402, "Music", true, false),
            (9648, "Mystery", true, true), (10749, "Romance", true, false), (878, "Science Fiction", true, false),
            (10770, "TV Movie", true, false), (53, "Thriller", true, false), (10752, "War", true, false),
            (37, "Western", true, true), (10759, "Action & Adventure", false, true), (10762, "Kids", false, true),
            (10763, "News", false, true), (10764, "Reality", false, true), (10765, "Sci-Fi & Fantasy", false, true),
            (10766, "Soap", false, true), (10767, "Talk", false, true), (10768, "War & Politics", false, true),
        ];
        b.HasData(genres.Select((g, i) => new Genre
        {
            Id = i + 1, TmdbGenreId = g.Item1, Name = g.Item2, AppliesToMovies = g.Item3, AppliesToTv = g.Item4,
        }));
    }
}

public sealed class LanguageSeed : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> b)
    {
        (string, string, string)[] languages =
        [
            ("bn", "Bengali", "বাংলা"), ("en", "English", "English"), ("hi", "Hindi", "हिन्दी"),
            ("ko", "Korean", "한국어"), ("ja", "Japanese", "日本語"), ("zh", "Mandarin", "普通话"),
            ("cn", "Cantonese", "粵語"), ("ta", "Tamil", "தமிழ்"), ("te", "Telugu", "తెలుగు"),
            ("ml", "Malayalam", "മലയാളം"), ("kn", "Kannada", "ಕನ್ನಡ"), ("mr", "Marathi", "मराठी"),
            ("pa", "Punjabi", "ਪੰਜਾਬੀ"), ("ur", "Urdu", "اردو"), ("es", "Spanish", "Español"),
            ("fr", "French", "Français"), ("de", "German", "Deutsch"), ("it", "Italian", "Italiano"),
            ("pt", "Portuguese", "Português"), ("ru", "Russian", "Русский"), ("tr", "Turkish", "Türkçe"),
            ("th", "Thai", "ไทย"), ("id", "Indonesian", "Bahasa Indonesia"), ("tl", "Tagalog", "Tagalog"),
            ("ar", "Arabic", "العربية"), ("fa", "Persian", "فارسی"), ("sv", "Swedish", "Svenska"),
            ("da", "Danish", "Dansk"), ("no", "Norwegian", "Norsk"), ("pl", "Polish", "Polski"),
        ];
        b.HasData(languages.Select((l, i) => new Language { Id = i + 1, IsoCode = l.Item1, EnglishName = l.Item2, NativeName = l.Item3 }));
    }
}

public sealed class CountrySeed : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> b)
    {
        (string, string)[] countries =
        [
            ("BD", "Bangladesh"), ("IN", "India"), ("US", "United States"), ("GB", "United Kingdom"),
            ("KR", "South Korea"), ("JP", "Japan"), ("CN", "China"), ("HK", "Hong Kong"), ("TW", "Taiwan"),
            ("FR", "France"), ("DE", "Germany"), ("ES", "Spain"), ("IT", "Italy"), ("CA", "Canada"),
            ("AU", "Australia"), ("NZ", "New Zealand"), ("IE", "Ireland"), ("MX", "Mexico"), ("BR", "Brazil"),
            ("AR", "Argentina"), ("TR", "Turkey"), ("TH", "Thailand"), ("PK", "Pakistan"), ("ID", "Indonesia"),
            ("PH", "Philippines"), ("SE", "Sweden"), ("DK", "Denmark"), ("NO", "Norway"), ("RU", "Russia"),
            ("IR", "Iran"),
        ];
        b.HasData(countries.Select((c, i) => new Country { Id = i + 1, IsoCode = c.Item1, Name = c.Item2 }));
    }
}
