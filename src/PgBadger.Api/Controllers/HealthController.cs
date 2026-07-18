using Microsoft.AspNetCore.Mvc;
using PgBadger.Application.DTOs;
using PgBadger.Application.Services;

namespace PgBadger.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController(ReportHealthService healthService) : ControllerBase
{
    [HttpGet]
    [HttpGet("live")]
    [EndpointSummary("Returns API liveness.")]
    [EndpointDescription("Confirms that the API process is running without validating configured report sources.")]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> GetLiveness()
    {
        return Ok(healthService.GetLiveness());
    }

    [HttpGet("ready")]
    [EndpointSummary("Returns API readiness.")]
    [EndpointDescription("Validates that every configured source exists and contains a supported pgBadger JSON report.")]
    [ProducesResponseType<ReadinessHealthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ReadinessHealthResponse>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ReadinessHealthResponse>> GetReadiness(CancellationToken cancellationToken)
    {
        var response = await healthService.GetReadinessAsync(cancellationToken);

        return response.Ready
            ? Ok(response)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}
