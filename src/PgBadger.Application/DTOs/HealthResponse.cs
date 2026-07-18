namespace PgBadger.Application.DTOs;

public sealed record HealthResponse(
    string Status,
    string Service,
    DateTimeOffset Timestamp);

public sealed record ReadinessHealthResponse(
    bool Ready,
    string Status,
    string Service,
    DateTimeOffset Timestamp,
    IReadOnlyList<ReportSourceHealthResponse> Sources);

public sealed record ReportSourceHealthResponse(
    string Source,
    string Status,
    string? Error = null);
