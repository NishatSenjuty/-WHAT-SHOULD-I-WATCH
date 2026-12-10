using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatShouldIWatch.Domain.Common;
using WhatShouldIWatch.Domain.Entities;
using WhatShouldIWatch.Infrastructure.Identity;

namespace WhatShouldIWatch.Infrastructure.Persistence.Configurations;

internal static class UserOwnedExtensions
{
    /// <summary>
    /// Links a user-owned row to its Identity user with cascade delete. This is the only cascade path
    /// into user tables, which keeps SQL Server clear of multiple cascade paths.
    /// </summary>
    public static void OwnedByUser<T>(this EntityTypeBuilder<T> b) where T : class, IUserOwned
    {
        b.Property(x => x.UserId).HasMaxLength(450).IsRequired();
        b.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> b)
    {
        b.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
        b.Property(x => x.AvatarPath).HasMaxLength(300);
    }
}

public sealed class UserPreferencesConfiguration : IEntityTypeConfiguration<UserPreferences>
{
    public void Configure(EntityTypeBuilder<UserPreferences> b)
    {
        b.HasKey(x => x.UserId);
        b.OwnedByUser();
        b.Property(x => x.Region).HasMaxLength(2);
        b.Property(x => x.MinRating).HasPrecision(3, 1);
        b.HasOne(x => x.DefaultLanguage).WithMany().HasForeignKey(x => x.DefaultLanguageId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DefaultContentType).WithMany().HasForeignKey(x => x.DefaultContentTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserFavoriteGenreConfiguration : IEntityTypeConfiguration<UserFavoriteGenre>
{
    public void Configure(EntityTypeBuilder<UserFavoriteGenre> b)
    {
        b.HasKey(x => new { x.UserId, x.GenreId });
        b.OwnedByUser();
        b.HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserFavoriteLanguageConfiguration : IEntityTypeConfiguration<UserFavoriteLanguage>
{
    public void Configure(EntityTypeBuilder<UserFavoriteLanguage> b)
    {
        b.HasKey(x => new { x.UserId, x.LanguageId });
        b.OwnedByUser();
        b.HasOne(x => x.Language).WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserFavoriteCountryConfiguration : IEntityTypeConfiguration<UserFavoriteCountry>
{
    public void Configure(EntityTypeBuilder<UserFavoriteCountry> b)
    {
        b.HasKey(x => new { x.UserId, x.CountryId });
        b.OwnedByUser();
        b.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class NotificationPreferencesConfiguration : IEntityTypeConfiguration<NotificationPreferences>
{
    public void Configure(EntityTypeBuilder<NotificationPreferences> b)
    {
        b.HasKey(x => x.UserId);
        b.OwnedByUser();
    }
}
