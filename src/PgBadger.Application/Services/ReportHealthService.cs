using PgBadger.Application.DTOs;

namespace PgBadger.Application.Services;

public sealed class ReportHealthService
{
    public HealthResponse GetHealth()
    {
        return new HealthResponse(
            Status: "ok",
            Service: "PgBadger.Api",
            Timestamp: DateTimeOffset.UtcNow);
    }
}
