namespace WhatShouldIWatch.Application.DTOs.Lookups;

public sealed record GenreDto(int Id, string Name, bool Movies, bool Tv);

public sealed record LanguageDto(string Code, string EnglishName, string? NativeName);

public sealed record CountryDto(string Code, string Name);

public sealed record ContentTypeDto(string Code, string Name);

public sealed record LookupsDto(
    IReadOnlyList<GenreDto> Genres,
    IReadOnlyList<LanguageDto> Languages,
    IReadOnlyList<CountryDto> Countries,
    IReadOnlyList<ContentTypeDto> ContentTypes);
