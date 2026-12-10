using Microsoft.AspNetCore.Mvc;
using WhatShouldIWatch.Application.Common;
using WhatShouldIWatch.Application.DTOs.System;
using WhatShouldIWatch.Application.Services;

namespace WhatShouldIWatch.API.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController(IHealthService health) : ControllerBase
{
    /// <summary>Reports whether the database and TMDB are reachable.</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<HealthDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<HealthDto>>> Get(CancellationToken ct) =>
        Ok(ApiResponse<HealthDto>.Ok(await health.CheckAsync(ct)));
}
