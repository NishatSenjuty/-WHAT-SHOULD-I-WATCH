namespace WhatShouldIWatch.Application.DTOs.System;

/// <summary>Status of each dependency. "ok", "down" or "not_configured".</summary>
public sealed record HealthDto(string Status, string Database, string Tmdb, DateTime CheckedAtUtc);
