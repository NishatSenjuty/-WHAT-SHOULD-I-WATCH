using WhatShouldIWatch.Domain.Common;
using WhatShouldIWatch.Domain.Enums;

namespace WhatShouldIWatch.Domain.Entities;

/// <summary>A title in a user's library. Unique per (UserId, ContentId), which prevents duplicate watchlist entries.</summary>
public class UserLibraryEntry : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public LibraryStatus Status { get; set; } = LibraryStatus.WantToWatch;
    public DateTime StatusChangedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }
    public int RewatchCount { get; set; }
    public int? LastWatchedEpisodeId { get; set; }
    public Episode? LastWatchedEpisode { get; set; }
    /// <summary>Series-level summary recalculated from episode progress (0-100).</summary>
    public decimal ProgressPercent { get; set; }
}

public class UserFavorite : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public Content? Content { get; set; }
}

public class UserExcludedContent : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public ExclusionReason Reason { get; set; } = ExclusionReason.NotInterested;
}

public class UserRating : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    /// <summary>0.5 to 10, in steps of 0.5.</summary>
    public decimal Rating { get; set; }
    public DateTime RatedAt { get; set; }
}

public class UserReview : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool ContainsSpoilers { get; set; }
}

public class UserCollection : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<UserCollectionItem> Items { get; set; } = new List<UserCollectionItem>();
}

public class UserCollectionItem
{
    public int CollectionId { get; set; }
    public UserCollection? Collection { get; set; }
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int SortOrder { get; set; }
    public DateTime AddedAt { get; set; }
}

/// <summary>One watch of a movie or an episode.</summary>
public class UserWatchHistory : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int? EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    public DateTime WatchedAt { get; set; }
    public bool IsRewatch { get; set; }
    public decimal? Rating { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Episode-level progress, kept separate from the series summary in <see cref="UserLibraryEntry"/>.</summary>
public class UserEpisodeProgress : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public int EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    /// <summary>The series, stored for fast per-series progress queries.</summary>
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public DateTime WatchedAt { get; set; }
    public int WatchCount { get; set; } = 1;
}

public class UserRecommendation : AuditableEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public Guid BatchId { get; set; }
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public decimal Score { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? RequestJson { get; set; }
    public bool IsSaved { get; set; }
    public RecommendationFeedback? Feedback { get; set; }
}
