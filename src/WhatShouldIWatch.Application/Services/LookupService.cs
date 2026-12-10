using WhatShouldIWatch.Application.DTOs.Lookups;
using WhatShouldIWatch.Application.Interfaces.External;
using WhatShouldIWatch.Application.Interfaces.Persistence;
using WhatShouldIWatch.Domain.Entities;

namespace WhatShouldIWatch.Application.Services;

public interface ILookupService
{
    Task<LookupsDto> GetAllAsync(CancellationToken ct = default);
}

/// <summary>Filter options (genres, languages, countries, content types) read from seeded SQL tables.</summary>
public sealed class LookupService(
    IRepository<Genre> genres,
    IRepository<Language> languages,
    IRepository<Country> countries,
    IRepository<ContentType> contentTypes,
    ICacheService cache) : ILookupService
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

    public Task<LookupsDto> GetAllAsync(CancellationToken ct = default) =>
        cache.GetOrCreateAsync("lookups:all:v1", Lifetime, async token =>
        {
            var g = await genres.ListAsync(x => new GenreDto(x.TmdbGenreId, x.Name, x.AppliesToMovies, x.AppliesToTv), ct: token);
            var l = await languages.ListAsync(x => new LanguageDto(x.IsoCode, x.EnglishName, x.NativeName), ct: token);
            var c = await countries.ListAsync(x => new CountryDto(x.IsoCode, x.Name), ct: token);
            var t = await contentTypes.ListAsync(x => new ContentTypeDto(x.Code, x.Name), ct: token);
            return new LookupsDto(
                g.OrderBy(x => x.Name).ToList(),
                l.OrderBy(x => x.EnglishName).ToList(),
                c.OrderBy(x => x.Name).ToList(),
                t.ToList());
        }, persist: false, ct);
}
