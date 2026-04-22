using Microsoft.AspNetCore.Mvc;
using PgBadger.Application.DTOs;
using PgBadger.Application.Services;

namespace PgBadger.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController(ReportHealthService healthService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Returns service health.")]
    [EndpointDescription("Returns a lightweight service status without validating every configured source.")]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(healthService.GetHealth());
    }
}
