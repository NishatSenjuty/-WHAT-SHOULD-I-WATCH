using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatShouldIWatch.Domain.Entities;

namespace WhatShouldIWatch.Infrastructure.Persistence.Configurations;

public sealed class UserLibraryEntryConfiguration : IEntityTypeConfiguration<UserLibraryEntry>
{
    public void Configure(EntityTypeBuilder<UserLibraryEntry> b)
    {
        b.ToTable("UserLibrary");
        b.OwnedByUser();
        b.Property(x => x.Notes).HasMaxLength(4000);
        b.Property(x => x.ProgressPercent).HasPrecision(5, 1);
        b.HasIndex(x => new { x.UserId, x.ContentId }).IsUnique(); // no duplicate watchlist entries
        b.HasIndex(x => new { x.UserId, x.Status });
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LastWatchedEpisode).WithMany().HasForeignKey(x => x.LastWatchedEpisodeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserFavoriteConfiguration : IEntityTypeConfiguration<UserFavorite>
{
    public void Configure(EntityTypeBuilder<UserFavorite> b)
    {
        b.OwnedByUser();
        b.HasIndex(x => new { x.UserId, x.ContentId }).IsUnique();
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserExcludedContentConfiguration : IEntityTypeConfiguration<UserExcludedContent>
{
    public void Configure(EntityTypeBuilder<UserExcludedContent> b)
    {
        b.ToTable("UserExcludedContent");
        b.OwnedByUser();
        b.HasIndex(x => new { x.UserId, x.ContentId }).IsUnique();
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserRatingConfiguration : IEntityTypeConfiguration<UserRating>
{
    public void Configure(EntityTypeBuilder<UserRating> b)
    {
        b.ToTable(t => t.HasCheckConstraint("CK_UserRatings_Rating", "[Rating] >= 0.5 AND [Rating] <= 10"));
        b.OwnedByUser();
        b.Property(x => x.Rating).HasPrecision(3, 1);
        b.HasIndex(x => new { x.UserId, x.ContentId }).IsUnique();
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserReviewConfiguration : IEntityTypeConfiguration<UserReview>
{
    public void Configure(EntityTypeBuilder<UserReview> b)
    {
        b.OwnedByUser();
        b.Property(x => x.Body).IsRequired();
        b.HasIndex(x => new { x.UserId, x.ContentId }).IsUnique();
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserCollectionConfiguration : IEntityTypeConfiguration<UserCollection>
{
    public void Configure(EntityTypeBuilder<UserCollection> b)
    {
        b.OwnedByUser();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Description).HasMaxLength(500);
        b.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
    }
}

public sealed class UserCollectionItemConfiguration : IEntityTypeConfiguration<UserCollectionItem>
{
    public void Configure(EntityTypeBuilder<UserCollectionItem> b)
    {
        b.HasKey(x => new { x.CollectionId, x.ContentId });
        b.HasOne(x => x.Collection).WithMany(x => x.Items).HasForeignKey(x => x.CollectionId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserWatchHistoryConfiguration : IEntityTypeConfiguration<UserWatchHistory>
{
    public void Configure(EntityTypeBuilder<UserWatchHistory> b)
    {
        b.ToTable("UserWatchHistory");
        b.OwnedByUser();
        b.Property(x => x.Rating).HasPrecision(3, 1);
        b.Property(x => x.Notes).HasMaxLength(4000);
        b.HasIndex(x => new { x.UserId, x.WatchedAt });
        b.HasIndex(x => new { x.UserId, x.ContentId });
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Episode).WithMany().HasForeignKey(x => x.EpisodeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserEpisodeProgressConfiguration : IEntityTypeConfiguration<UserEpisodeProgress>
{
    public void Configure(EntityTypeBuilder<UserEpisodeProgress> b)
    {
        b.ToTable("UserEpisodeProgress");
        b.OwnedByUser();
        b.HasIndex(x => new { x.UserId, x.EpisodeId }).IsUnique();
        b.HasIndex(x => new { x.UserId, x.ContentId });
        b.HasOne(x => x.Episode).WithMany().HasForeignKey(x => x.EpisodeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserRecommendationConfiguration : IEntityTypeConfiguration<UserRecommendation>
{
    public void Configure(EntityTypeBuilder<UserRecommendation> b)
    {
        b.OwnedByUser();
        b.Property(x => x.Reason).HasMaxLength(500).IsRequired();
        b.Property(x => x.Score).HasPrecision(7, 3);
        b.HasIndex(x => new { x.UserId, x.BatchId });
        b.HasIndex(x => new { x.UserId, x.CreatedAt });
        b.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}
