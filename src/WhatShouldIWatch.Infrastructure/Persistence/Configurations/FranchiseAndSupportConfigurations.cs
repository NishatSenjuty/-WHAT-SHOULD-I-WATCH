using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatShouldIWatch.Domain.Entities;

namespace WhatShouldIWatch.Infrastructure.Persistence.Configurations;

public sealed class FranchiseConfiguration : IEntityTypeConfiguration<Franchise>
{
    public void Configure(EntityTypeBuilder<Franchise> b)
    {
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        b.Property(x => x.PosterPath).HasMaxLength(200);
        b.Property(x => x.BackdropPath).HasMaxLength(200);
        b.HasIndex(x => x.Slug).IsUnique();
        b.HasIndex(x => x.TmdbCollectionId).IsUnique().HasFilter("[TmdbCollectionId] IS NOT NULL");
    }
}

public sealed class FranchiseContentConfiguration : IEntityTypeConfiguration<FranchiseContent>
{
    public void Configure(EntityTypeBuilder<FranchiseContent> b)
    {
        b.ToTable("FranchiseContent");
        b.Property(x => x.Note).HasMaxLength(300);
        b.HasIndex(x => new { x.FranchiseId, x.ContentId }).IsUnique();
        b.HasOne(x => x.Franchise).WithMany(x => x.Items).HasForeignKey(x => x.FranchiseId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FranchiseWatchOrderConfiguration : IEntityTypeConfiguration<FranchiseWatchOrder>
{
    public void Configure(EntityTypeBuilder<FranchiseWatchOrder> b)
    {
        b.HasIndex(x => new { x.FranchiseId, x.OrderType, x.Position }).IsUnique();
        b.HasIndex(x => new { x.FranchiseId, x.OrderType, x.ContentId }).IsUnique();
        b.HasOne(x => x.Franchise).WithMany(x => x.WatchOrders).HasForeignKey(x => x.FranchiseId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SearchHistoryConfiguration : IEntityTypeConfiguration<SearchHistory>
{
    public void Configure(EntityTypeBuilder<SearchHistory> b)
    {
        b.ToTable("SearchHistory");
        b.OwnedByUser();
        b.Property(x => x.Query).HasMaxLength(200).IsRequired();
        b.HasIndex(x => new { x.UserId, x.CreatedAt });
        b.HasIndex(x => x.CreatedAt);
    }
}

public sealed class UserNotificationConfiguration : IEntityTypeConfiguration<UserNotification>
{
    public void Configure(EntityTypeBuilder<UserNotification> b)
    {
        b.OwnedByUser();
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Message).HasMaxLength(1000).IsRequired();
        b.Property(x => x.DedupeKey).HasMaxLength(200).IsRequired();
        b.HasIndex(x => new { x.UserId, x.DedupeKey }).IsUnique();
        b.HasIndex(x => new { x.UserId, x.ReadAt });
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Episode).WithMany().HasForeignKey(x => x.EpisodeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ApiCacheEntryConfiguration : IEntityTypeConfiguration<ApiCacheEntry>
{
    public void Configure(EntityTypeBuilder<ApiCacheEntry> b)
    {
        b.ToTable("ApiCache");
        b.Property(x => x.CacheKey).HasMaxLength(450).IsRequired();
        b.Property(x => x.ResponseJson).IsRequired();
        b.HasIndex(x => x.CacheKey).IsUnique();
        b.HasIndex(x => x.ExpiresAt);
    }
}
