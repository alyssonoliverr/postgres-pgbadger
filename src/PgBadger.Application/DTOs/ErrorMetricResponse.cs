namespace PgBadger.Application.DTOs;

public sealed record ErrorMetricResponse(
    string Message,
    long Count,
    IReadOnlyList<string> Examples);
