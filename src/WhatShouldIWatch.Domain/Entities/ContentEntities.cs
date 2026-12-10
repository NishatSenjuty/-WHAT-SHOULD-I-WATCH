using WhatShouldIWatch.Domain.Common;
using WhatShouldIWatch.Domain.Enums;

namespace WhatShouldIWatch.Domain.Entities;

/// <summary>One movie or TV title copied from TMDB. Shared by all users; unique on (TmdbId, MediaType).</summary>
public class Content : AuditableEntity
{
    public int TmdbId { get; set; }
    public MediaType MediaType { get; set; }
    public int ContentTypeId { get; set; }
    public ContentType? ContentType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string? Overview { get; set; }
    public int? OriginalLanguageId { get; set; }
    public Language? OriginalLanguage { get; set; }
    /// <summary>Release date for movies, first air date for TV.</summary>
    public DateOnly? ReleaseDate { get; set; }
    public DateOnly? LastAirDate { get; set; }
    public string? Status { get; set; }
    /// <summary>Movie runtime, or typical episode runtime for TV.</summary>
    public int? RuntimeMinutes { get; set; }
    public int? NumberOfSeasons { get; set; }
    public int? NumberOfEpisodes { get; set; }
    public string? PosterPath { get; set; }
    public string? BackdropPath { get; set; }
    public decimal? VoteAverage { get; set; }
    public int? VoteCount { get; set; }
    public decimal? Popularity { get; set; }
    public string? ImdbId { get; set; }
    public DateTime? MetadataRefreshedAt { get; set; }

    public ICollection<ContentGenre> Genres { get; set; } = new List<ContentGenre>();
    public ICollection<ContentCountry> Countries { get; set; } = new List<ContentCountry>();
    public ICollection<ContentCast> Cast { get; set; } = new List<ContentCast>();
    public ICollection<ContentCrew> Crew { get; set; } = new List<ContentCrew>();
    public ICollection<ContentProductionCompany> ProductionCompanies { get; set; } = new List<ContentProductionCompany>();
    public ICollection<Season> Seasons { get; set; } = new List<Season>();
}

/// <summary>Finer-grained kind (Movie, TV series, Miniseries, Anime ...). Lookup table, seeded.</summary>
public class ContentType : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class Genre : BaseEntity
{
    public int TmdbGenreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool AppliesToMovies { get; set; }
    public bool AppliesToTv { get; set; }
}

public class ContentGenre
{
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
}

public class Language : BaseEntity
{
    /// <summary>ISO 639-1 code, for example "bn", "ko", "ja".</summary>
    public string IsoCode { get; set; } = string.Empty;
    public string EnglishName { get; set; } = string.Empty;
    public string? NativeName { get; set; }
}

public class Country : BaseEntity
{
    /// <summary>ISO 3166-1 alpha-2 code, for example "BD", "KR".</summary>
    public string IsoCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class ContentCountry
{
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int CountryId { get; set; }
    public Country? Country { get; set; }
}

public class Person : AuditableEntity
{
    public int TmdbPersonId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? KnownForDepartment { get; set; }
    public string? ProfilePath { get; set; }
    public string? Biography { get; set; }
    public DateOnly? Birthday { get; set; }
    public string? PlaceOfBirth { get; set; }
}

public class ContentCast : BaseEntity
{
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int PersonId { get; set; }
    public Person? Person { get; set; }
    public string CharacterName { get; set; } = string.Empty;
    public int CastOrder { get; set; }
}

public class ContentCrew : BaseEntity
{
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int PersonId { get; set; }
    public Person? Person { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
}

public class ProductionCompany : BaseEntity
{
    public int TmdbCompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LogoPath { get; set; }
    public int? OriginCountryId { get; set; }
    public Country? OriginCountry { get; set; }
}

public class ContentProductionCompany
{
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int ProductionCompanyId { get; set; }
    public ProductionCompany? ProductionCompany { get; set; }
}

public class Season : AuditableEntity
{
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int? TmdbSeasonId { get; set; }
    public int SeasonNumber { get; set; }
    public string? Name { get; set; }
    public string? Overview { get; set; }
    public DateOnly? AirDate { get; set; }
    public int EpisodeCount { get; set; }
    public string? PosterPath { get; set; }
    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
}

public class Episode : AuditableEntity
{
    public int SeasonId { get; set; }
    public Season? Season { get; set; }
    public int TmdbEpisodeId { get; set; }
    public int EpisodeNumber { get; set; }
    public string? Name { get; set; }
    public string? Overview { get; set; }
    public DateOnly? AirDate { get; set; }
    public int? RuntimeMinutes { get; set; }
    public string? StillPath { get; set; }
}
