using WhatShouldIWatch.Domain.Rules;

namespace WhatShouldIWatch.Tests.Domain;

public class ProgressCalculatorTests
{
    [Theory]
    [InlineData(0, 62, 0)]
    [InlineData(12, 62, 19.4)]
    [InlineData(62, 62, 100)]
    [InlineData(70, 62, 100)]
    [InlineData(5, 0, 0)]
    public void Percent_is_rounded_and_clamped(int watched, int total, decimal expected) =>
        Assert.Equal(expected, ProgressCalculator.Percent(watched, total));

    [Fact]
    public void Series_is_complete_only_when_every_aired_episode_is_watched()
    {
        Assert.False(ProgressCalculator.IsComplete(12, 13));
        Assert.True(ProgressCalculator.IsComplete(13, 13));
        Assert.False(ProgressCalculator.IsComplete(0, 0));
    }
}
