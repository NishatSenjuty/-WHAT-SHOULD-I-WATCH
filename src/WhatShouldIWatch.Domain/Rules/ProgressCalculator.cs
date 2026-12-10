namespace WhatShouldIWatch.Domain.Rules;

/// <summary>Pure rules for series progress, shared by services and tests.</summary>
public static class ProgressCalculator
{
    /// <summary>Percent of episodes watched, rounded to one decimal, clamped to 0-100.</summary>
    public static decimal Percent(int watchedEpisodes, int totalEpisodes)
    {
        if (totalEpisodes <= 0 || watchedEpisodes <= 0) return 0m;
        var value = Math.Round(watchedEpisodes * 100m / totalEpisodes, 1);
        return Math.Min(100m, value);
    }

    /// <summary>A series is complete when every aired episode has been watched.</summary>
    public static bool IsComplete(int watchedEpisodes, int airedEpisodes) =>
        airedEpisodes > 0 && watchedEpisodes >= airedEpisodes;
}
