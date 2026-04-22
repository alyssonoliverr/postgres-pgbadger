using Microsoft.AspNetCore.Mvc;
using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;

namespace PgBadger.Api.Controllers;

[ApiController]
[Route("compare")]
public sealed class CompareController(IPgBadgerComparisonService comparisonService) : ControllerBase
{
    [HttpGet("overview")]
    [EndpointSummary("Compares normalized overview metrics between two sources.")]
    [EndpointDescription("Requires left and right source names. Returns absolute and percentage differences where meaningful.")]
    [ProducesResponseType<CompareOverviewResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompareOverview(
        [FromQuery] string? left,
        [FromQuery] string? right,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] double? thresholdMs,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateSources(left, right);
        if (validationError is not null)
        {
            return validationError;
        }

        return Ok(await comparisonService.CompareOverviewAsync(left!, right!, new MetricFilters(From: from, To: to, ThresholdMs: thresholdMs), cancellationToken));
    }

    [HttpGet("errors")]
    [EndpointSummary("Compares aggregated errors between two sources.")]
    [EndpointDescription("Requires left and right source names. Supports limit.")]
    [ProducesResponseType<CompareErrorsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompareErrors(
        [FromQuery] string? left,
        [FromQuery] string? right,
        [FromQuery] int? limit,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateSources(left, right);
        if (validationError is not null)
        {
            return validationError;
        }

        return Ok(await comparisonService.CompareErrorsAsync(left!, right!, new MetricFilters(limit, from, to), cancellationToken));
    }

    [HttpGet("slow-queries")]
    [EndpointSummary("Compares slow queries between two sources.")]
    [EndpointDescription("Requires left and right source names. Supports limit, from, to, and thresholdMs.")]
    [ProducesResponseType<CompareSlowQueriesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompareSlowQueries(
        [FromQuery] string? left,
        [FromQuery] string? right,
        [FromQuery] int? limit,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] double? thresholdMs,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateSources(left, right);
        if (validationError is not null)
        {
            return validationError;
        }

        return Ok(await comparisonService.CompareSlowQueriesAsync(left!, right!, new MetricFilters(limit, from, to, thresholdMs), cancellationToken));
    }

    private ActionResult? ValidateSources(string? left, string? right)
    {
        if (string.IsNullOrWhiteSpace(left))
        {
            return BadRequest(new ApiErrorResponse("Left source is required"));
        }

        if (string.IsNullOrWhiteSpace(right))
        {
            return BadRequest(new ApiErrorResponse("Right source is required"));
        }

        return null;
    }
}
