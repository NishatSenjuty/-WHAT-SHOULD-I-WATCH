using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatShouldIWatch.Domain.Entities;

namespace WhatShouldIWatch.Infrastructure.Persistence.Configurations;

public sealed class ContentConfiguration : IEntityTypeConfiguration<Content>
{
    public void Configure(EntityTypeBuilder<Content> b)
    {
        b.ToTable("Content");
        b.Property(x => x.Title).HasMaxLength(300).IsRequired();
        b.Property(x => x.OriginalTitle).HasMaxLength(300);
        b.Property(x => x.Status).HasMaxLength(50);
        b.Property(x => x.PosterPath).HasMaxLength(200);
        b.Property(x => x.BackdropPath).HasMaxLength(200);
        b.Property(x => x.ImdbId).HasMaxLength(20);
        b.Property(x => x.VoteAverage).HasPrecision(3, 1);
        b.Property(x => x.Popularity).HasPrecision(12, 3);

        // One row per TMDB title: TMDB ids are unique only within a media type.
        b.HasIndex(x => new { x.TmdbId, x.MediaType }).IsUnique();
        b.HasIndex(x => x.Title);
        b.HasIndex(x => x.OriginalTitle);
        b.HasIndex(x => x.ReleaseDate);
        b.HasIndex(x => x.OriginalLanguageId);

        b.HasOne(x => x.ContentType).WithMany().HasForeignKey(x => x.ContentTypeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.OriginalLanguage).WithMany().HasForeignKey(x => x.OriginalLanguageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ContentTypeConfiguration : IEntityTypeConfiguration<ContentType>
{
    public void Configure(EntityTypeBuilder<ContentType> b)
    {
        b.Property(x => x.Code).HasMaxLength(40).IsRequired();
        b.Property(x => x.Name).HasMaxLength(60).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> b)
    {
        b.Property(x => x.Name).HasMaxLength(60).IsRequired();
        b.HasIndex(x => x.TmdbGenreId).IsUnique();
    }
}

public sealed class ContentGenreConfiguration : IEntityTypeConfiguration<ContentGenre>
{
    public void Configure(EntityTypeBuilder<ContentGenre> b)
    {
        b.HasKey(x => new { x.ContentId, x.GenreId });
        b.HasIndex(x => x.GenreId);
        b.HasOne(x => x.Content).WithMany(x => x.Genres).HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> b)
    {
        b.Property(x => x.IsoCode).HasMaxLength(5).IsRequired();
        b.Property(x => x.EnglishName).HasMaxLength(80).IsRequired();
        b.Property(x => x.NativeName).HasMaxLength(80);
        b.HasIndex(x => x.IsoCode).IsUnique();
    }
}

public sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> b)
    {
        b.ToTable("Countries");
        b.Property(x => x.IsoCode).HasMaxLength(2).IsRequired();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.IsoCode).IsUnique();
    }
}

public sealed class ContentCountryConfiguration : IEntityTypeConfiguration<ContentCountry>
{
    public void Configure(EntityTypeBuilder<ContentCountry> b)
    {
        b.HasKey(x => new { x.ContentId, x.CountryId });
        b.HasIndex(x => x.CountryId);
        b.HasOne(x => x.Content).WithMany(x => x.Countries).HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> b)
    {
        b.ToTable("People");
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.KnownForDepartment).HasMaxLength(60);
        b.Property(x => x.ProfilePath).HasMaxLength(200);
        b.Property(x => x.PlaceOfBirth).HasMaxLength(200);
        b.HasIndex(x => x.TmdbPersonId).IsUnique();
        b.HasIndex(x => x.Name);
    }
}

public sealed class ContentCastConfiguration : IEntityTypeConfiguration<ContentCast>
{
    public void Configure(EntityTypeBuilder<ContentCast> b)
    {
        b.ToTable("ContentCast");
        b.Property(x => x.CharacterName).HasMaxLength(300);
        b.HasIndex(x => new { x.ContentId, x.PersonId, x.CharacterName }).IsUnique();
        b.HasIndex(x => x.PersonId);
        b.HasOne(x => x.Content).WithMany(x => x.Cast).HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Person).WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ContentCrewConfiguration : IEntityTypeConfiguration<ContentCrew>
{
    public void Configure(EntityTypeBuilder<ContentCrew> b)
    {
        b.ToTable("ContentCrew");
        b.Property(x => x.Department).HasMaxLength(60);
        b.Property(x => x.Job).HasMaxLength(100);
        b.HasIndex(x => new { x.ContentId, x.PersonId, x.Job }).IsUnique();
        b.HasIndex(x => new { x.PersonId, x.Job });
        b.HasOne(x => x.Content).WithMany(x => x.Crew).HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Person).WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ProductionCompanyConfiguration : IEntityTypeConfiguration<ProductionCompany>
{
    public void Configure(EntityTypeBuilder<ProductionCompany> b)
    {
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.LogoPath).HasMaxLength(200);
        b.HasIndex(x => x.TmdbCompanyId).IsUnique();
        b.HasOne(x => x.OriginCountry).WithMany().HasForeignKey(x => x.OriginCountryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ContentProductionCompanyConfiguration : IEntityTypeConfiguration<ContentProductionCompany>
{
    public void Configure(EntityTypeBuilder<ContentProductionCompany> b)
    {
        b.HasKey(x => new { x.ContentId, x.ProductionCompanyId });
        b.HasOne(x => x.Content).WithMany(x => x.ProductionCompanies).HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.ProductionCompany).WithMany().HasForeignKey(x => x.ProductionCompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SeasonConfiguration : IEntityTypeConfiguration<Season>
{
    public void Configure(EntityTypeBuilder<Season> b)
    {
        b.Property(x => x.Name).HasMaxLength(200);
        b.Property(x => x.PosterPath).HasMaxLength(200);
        b.HasIndex(x => new { x.ContentId, x.SeasonNumber }).IsUnique();
        b.HasOne(x => x.Content).WithMany(x => x.Seasons).HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
{
    public void Configure(EntityTypeBuilder<Episode> b)
    {
        b.Property(x => x.Name).HasMaxLength(300);
        b.Property(x => x.StillPath).HasMaxLength(200);
        b.HasIndex(x => new { x.SeasonId, x.EpisodeNumber }).IsUnique();
        b.HasIndex(x => x.TmdbEpisodeId).IsUnique();
        b.HasIndex(x => x.AirDate);
        b.HasOne(x => x.Season).WithMany(x => x.Episodes).HasForeignKey(x => x.SeasonId).OnDelete(DeleteBehavior.Cascade);
    }
}
