namespace PgBadger.Application.DTOs;

public sealed record MetricsOverviewResponse(
    string Source,
    long TotalQueries,
    long TotalErrors,
    long TotalConnections,
    long TotalSessions,
    long SlowQueryCount,
    double SlowestQueryDurationMs,
    double? AverageQueryDurationMs,
    ReportPeriodResponse ReportPeriod);

public sealed record ReportPeriodResponse(
    DateTime? FirstLogAt,
    DateTime? LastLogAt);
