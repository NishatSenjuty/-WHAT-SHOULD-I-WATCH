namespace WhatShouldIWatch.Domain.Enums;

/// <summary>TMDB's two media types. TMDB ids are unique only within a media type.</summary>
public enum MediaType : byte { Movie = 1, Tv = 2 }

public enum LibraryStatus : byte { WantToWatch = 1, Watching = 2, Completed = 3, OnHold = 4, Dropped = 5 }

public enum ExclusionReason : byte { NotInterested = 1, RejectedRecommendation = 2 }

public enum WatchOrderType : byte { Release = 1, Chronological = 2, Recommended = 3 }

public enum WatchOrderSource : byte { Tmdb = 1, Editorial = 2 }

public enum ThemePreference : byte { Dark = 1, Light = 2, System = 3 }

public enum SortPreference : byte { Popularity = 1, HighestRated = 2, Latest = 3, Oldest = 4, Alphabetical = 5 }

public enum RecommendationFeedback : byte { Useful = 1, NotUseful = 2 }

public enum NotificationType : byte { NewEpisode = 1, NewSeason = 2, UpcomingRelease = 3, Recommendation = 4, WatchlistReminder = 5 }
