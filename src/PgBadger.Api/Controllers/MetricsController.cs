using Microsoft.AspNetCore.Mvc;
using PgBadger.Api.Validation;
using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;

namespace PgBadger.Api.Controllers;

[ApiController]
[Route("metrics")]
public sealed class MetricsController(IPgBadgerMetricsService metricsService) : ControllerBase
{
    [HttpGet("overview")]
    [EndpointSummary("Returns normalized overview metrics for a report source.")]
    [EndpointDescription("Requires source. Optional thresholdMs controls which ranked queries are treated as slow.")]
    [ProducesResponseType<MetricsOverviewResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetOverview(
        [FromQuery] string? source,
        [FromQuery] double? thresholdMs,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return BadRequest(new ApiErrorResponse("Source is required"));
        }

        var filterError = MetricFilterValidator.Validate(thresholdMs: thresholdMs);
        if (filterError is not null)
        {
            return BadRequest(filterError);
        }

        return Ok(await metricsService.GetOverviewAsync(
            source,
            new MetricFilters(ThresholdMs: thresholdMs),
            cancellationToken));
    }

    [HttpGet("errors")]
    [EndpointSummary("Returns aggregated errors for a report source.")]
    [EndpointDescription("Requires source. Optional limit controls the number of returned error groups.")]
    [ProducesResponseType<IReadOnlyList<ErrorMetricResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetErrors(
        [FromQuery] string? source,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return BadRequest(new ApiErrorResponse("Source is required"));
        }

        var filterError = MetricFilterValidator.Validate(limit: limit);
        if (filterError is not null)
        {
            return BadRequest(filterError);
        }

        return Ok(await metricsService.GetErrorsAsync(
            source,
            new MetricFilters(Limit: limit),
            cancellationToken));
    }

    [HttpGet("slow-queries")]
    [EndpointSummary("Returns slow queries for a report source.")]
    [EndpointDescription("Requires source. Supports limit, from, to, and thresholdMs. If thresholdMs is omitted, the configured default is used.")]
    [ProducesResponseType<IReadOnlyList<SlowQueryMetricResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetSlowQueries(
        [FromQuery] string? source,
        [FromQuery] int? limit,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] double? thresholdMs,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return BadRequest(new ApiErrorResponse("Source is required"));
        }

        var filterError = MetricFilterValidator.Validate(limit, from, to, thresholdMs);
        if (filterError is not null)
        {
            return BadRequest(filterError);
        }

        return Ok(await metricsService.GetSlowQueriesAsync(
            source,
            new MetricFilters(limit, from, to, thresholdMs),
            cancellationToken));
    }
}
