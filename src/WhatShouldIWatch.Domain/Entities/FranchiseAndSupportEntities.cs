using WhatShouldIWatch.Domain.Common;
using WhatShouldIWatch.Domain.Enums;

namespace WhatShouldIWatch.Domain.Entities;

public class Franchise : AuditableEntity
{
    /// <summary>TMDB collection id, when the franchise maps to one.</summary>
    public int? TmdbCollectionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PosterPath { get; set; }
    public string? BackdropPath { get; set; }
    /// <summary>True when the franchise is editorially maintained rather than taken from TMDB.</summary>
    public bool IsCurated { get; set; }
    public ICollection<FranchiseContent> Items { get; set; } = new List<FranchiseContent>();
    public ICollection<FranchiseWatchOrder> WatchOrders { get; set; } = new List<FranchiseWatchOrder>();
}

public class FranchiseContent : BaseEntity
{
    public int FranchiseId { get; set; }
    public Franchise? Franchise { get; set; }
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public string? Note { get; set; }
}

public class FranchiseWatchOrder : BaseEntity
{
    public int FranchiseId { get; set; }
    public Franchise? Franchise { get; set; }
    public WatchOrderType OrderType { get; set; }
    public int ContentId { get; set; }
    public Content? Content { get; set; }
    public int Position { get; set; }
    public WatchOrderSource Source { get; set; }
}

public class SearchHistory : BaseEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UserNotification : BaseEntity, IUserOwned
{
    public string UserId { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? ContentId { get; set; }
    public Content? Content { get; set; }
    public int? EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    /// <summary>Unique per user, so the same alert is never created twice.</summary>
    public string DedupeKey { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

/// <summary>Raw TMDB response cached by key (second cache level after memory).</summary>
public class ApiCacheEntry : BaseEntity
{
    public string CacheKey { get; set; } = string.Empty;
    public string ResponseJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}
