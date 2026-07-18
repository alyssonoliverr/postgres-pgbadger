namespace PgBadger.Application.DTOs;

public sealed record CompareOverviewResponse(
    string LeftSource,
    string RightSource,
    ComparableOverviewMetrics Left,
    ComparableOverviewMetrics Right,
    OverviewDiffResponse Diff);

public sealed record ComparableOverviewMetrics(
    long TotalQueries,
    long TotalErrors,
    long TotalConnections,
    long TotalSessions,
    long SlowQuerySampleCount,
    double SlowestQueryDurationMs,
    double? AverageQueryDurationMs,
    ReportPeriodResponse ReportPeriod);

public sealed record OverviewDiffResponse(
    double TotalQueriesAbsolute,
    double? TotalQueriesPercent,
    double TotalErrorsAbsolute,
    double? TotalErrorsPercent,
    double TotalConnectionsAbsolute,
    double? TotalConnectionsPercent,
    double TotalSessionsAbsolute,
    double? TotalSessionsPercent,
    double SlowQuerySampleCountAbsolute,
    double? SlowQuerySampleCountPercent,
    double SlowestQueryDurationMsAbsolute,
    double? SlowestQueryDurationMsPercent,
    double? AverageQueryDurationMsAbsolute,
    double? AverageQueryDurationMsPercent);
