using Microsoft.AspNetCore.Identity;

namespace WhatShouldIWatch.Infrastructure.Identity;

/// <summary>ASP.NET Core Identity user with profile fields.</summary>
public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
