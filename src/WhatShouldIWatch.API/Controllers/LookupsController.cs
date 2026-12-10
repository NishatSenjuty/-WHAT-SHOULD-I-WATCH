using Microsoft.AspNetCore.Mvc;
using WhatShouldIWatch.Application.Common;
using WhatShouldIWatch.Application.DTOs.Lookups;
using WhatShouldIWatch.Application.Services;

namespace WhatShouldIWatch.API.Controllers;

[ApiController]
[Route("api/lookups")]
public sealed class LookupsController(ILookupService lookups) : ControllerBase
{
    /// <summary>Genres, languages, countries and content types for filters.</summary>
    [HttpGet]
    [ResponseCache(Duration = 3600)]
    [ProducesResponseType<ApiResponse<LookupsDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<LookupsDto>>> Get(CancellationToken ct) =>
        Ok(ApiResponse<LookupsDto>.Ok(await lookups.GetAllAsync(ct)));
}
