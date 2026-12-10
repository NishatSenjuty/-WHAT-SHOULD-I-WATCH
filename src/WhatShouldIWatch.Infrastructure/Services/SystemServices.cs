using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using WhatShouldIWatch.Application.Interfaces.External;

namespace WhatShouldIWatch.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

/// <summary>Reads the signed-in user from the auth cookie. User ids never come from request bodies.</summary>
public sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? UserId => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    public bool IsAuthenticated => accessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
