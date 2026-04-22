namespace PgBadger.Application.DTOs;

public sealed record SlowQueryMetricResponse(
    int Rank,
    double DurationMs,
    DateTime? ExecutedAt,
    string? Database,
    string? User,
    string? Application,
    string? Client,
    string Query);
