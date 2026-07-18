namespace PgBadger.Application.DTOs;

public sealed record CompareSlowQueriesResponse(
    string LeftSource,
    string RightSource,
    IReadOnlyList<SlowQueryMetricResponse> Left,
    IReadOnlyList<SlowQueryMetricResponse> Right,
    SlowQueryComparisonSummary Diff);

public sealed record SlowQueryComparisonSummary(
    long SlowQuerySampleCountAbsolute,
    double? SlowQuerySampleCountPercent,
    double SlowestQueryDurationMsAbsolute,
    double? SlowestQueryDurationMsPercent);
