using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;

namespace PgBadger.Application.Services;

public sealed class PgBadgerComparisonService(IPgBadgerMetricsService metricsService) : IPgBadgerComparisonService
{
    public async Task<CompareOverviewResponse> CompareOverviewAsync(
        string left,
        string right,
        MetricFilters filters,
        CancellationToken cancellationToken)
    {
        var leftOverview = await metricsService.GetOverviewAsync(left, filters, cancellationToken);
        var rightOverview = await metricsService.GetOverviewAsync(right, filters, cancellationToken);

        var leftComparable = ToComparable(leftOverview);
        var rightComparable = ToComparable(rightOverview);

        return new CompareOverviewResponse(
            LeftSource: left,
            RightSource: right,
            Left: leftComparable,
            Right: rightComparable,
            Diff: new OverviewDiffResponse(
                TotalQueriesAbsolute: AbsoluteDiff(leftComparable.TotalQueries, rightComparable.TotalQueries),
                TotalQueriesPercent: PercentDiff(leftComparable.TotalQueries, rightComparable.TotalQueries),
                TotalErrorsAbsolute: AbsoluteDiff(leftComparable.TotalErrors, rightComparable.TotalErrors),
                TotalErrorsPercent: PercentDiff(leftComparable.TotalErrors, rightComparable.TotalErrors),
                TotalConnectionsAbsolute: AbsoluteDiff(leftComparable.TotalConnections, rightComparable.TotalConnections),
                TotalConnectionsPercent: PercentDiff(leftComparable.TotalConnections, rightComparable.TotalConnections),
                TotalSessionsAbsolute: AbsoluteDiff(leftComparable.TotalSessions, rightComparable.TotalSessions),
                TotalSessionsPercent: PercentDiff(leftComparable.TotalSessions, rightComparable.TotalSessions),
                SlowQuerySampleCountAbsolute: AbsoluteDiff(leftComparable.SlowQuerySampleCount, rightComparable.SlowQuerySampleCount),
                SlowQuerySampleCountPercent: PercentDiff(leftComparable.SlowQuerySampleCount, rightComparable.SlowQuerySampleCount),
                SlowestQueryDurationMsAbsolute: AbsoluteDiff(leftComparable.SlowestQueryDurationMs, rightComparable.SlowestQueryDurationMs),
                SlowestQueryDurationMsPercent: PercentDiff(leftComparable.SlowestQueryDurationMs, rightComparable.SlowestQueryDurationMs),
                AverageQueryDurationMsAbsolute: NullableAbsoluteDiff(leftComparable.AverageQueryDurationMs, rightComparable.AverageQueryDurationMs),
                AverageQueryDurationMsPercent: NullablePercentDiff(leftComparable.AverageQueryDurationMs, rightComparable.AverageQueryDurationMs)));
    }

    public async Task<CompareErrorsResponse> CompareErrorsAsync(
        string left,
        string right,
        MetricFilters filters,
        CancellationToken cancellationToken)
    {
        var leftErrors = await metricsService.GetErrorsAsync(left, filters with { Limit = null }, cancellationToken);
        var rightErrors = await metricsService.GetErrorsAsync(right, filters with { Limit = null }, cancellationToken);
        var messages = leftErrors.Select(error => error.Message)
            .Concat(rightErrors.Select(error => error.Message))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        var compared = messages
            .Select(message =>
            {
                var leftError = leftErrors.FirstOrDefault(error => string.Equals(error.Message, message, StringComparison.OrdinalIgnoreCase));
                var rightError = rightErrors.FirstOrDefault(error => string.Equals(error.Message, message, StringComparison.OrdinalIgnoreCase));
                var leftCount = leftError?.Count ?? 0;
                var rightCount = rightError?.Count ?? 0;

                return new ComparedErrorMetricResponse(
                    Message: message,
                    LeftCount: leftCount,
                    RightCount: rightCount,
                    CountDiffAbsolute: rightCount - leftCount,
                    CountDiffPercent: PercentDiff(leftCount, rightCount),
                    LeftExamples: leftError?.Examples ?? [],
                    RightExamples: rightError?.Examples ?? []);
            })
            .OrderByDescending(error => Math.Abs(error.CountDiffAbsolute))
            .ThenBy(error => error.Message, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (filters.Limit is > 0)
        {
            compared = compared.Take(filters.Limit.Value).ToArray();
        }

        return new CompareErrorsResponse(left, right, compared);
    }

    public async Task<CompareSlowQueriesResponse> CompareSlowQueriesAsync(
        string left,
        string right,
        MetricFilters filters,
        CancellationToken cancellationToken)
    {
        var comparisonFilters = filters with { Limit = null };
        var leftQueries = await metricsService.GetSlowQueriesAsync(left, comparisonFilters, cancellationToken);
        var rightQueries = await metricsService.GetSlowQueriesAsync(right, comparisonFilters, cancellationToken);
        var leftSlowest = leftQueries.FirstOrDefault()?.DurationMs ?? 0;
        var rightSlowest = rightQueries.FirstOrDefault()?.DurationMs ?? 0;

        return new CompareSlowQueriesResponse(
            LeftSource: left,
            RightSource: right,
            Left: ApplyLimit(leftQueries, filters.Limit),
            Right: ApplyLimit(rightQueries, filters.Limit),
            Diff: new SlowQueryComparisonSummary(
                SlowQuerySampleCountAbsolute: rightQueries.Count - leftQueries.Count,
                SlowQuerySampleCountPercent: PercentDiff(leftQueries.Count, rightQueries.Count),
                SlowestQueryDurationMsAbsolute: rightSlowest - leftSlowest,
                SlowestQueryDurationMsPercent: PercentDiff(leftSlowest, rightSlowest)));
    }

    private static ComparableOverviewMetrics ToComparable(MetricsOverviewResponse overview) =>
        new(
            overview.TotalQueries,
            overview.TotalErrors,
            overview.TotalConnections,
            overview.TotalSessions,
            overview.SlowQuerySampleCount,
            overview.SlowestQueryDurationMs,
            overview.AverageQueryDurationMs,
            overview.ReportPeriod);

    private static IReadOnlyList<T> ApplyLimit<T>(IReadOnlyList<T> items, int? limit) =>
        limit is > 0 ? items.Take(limit.Value).ToArray() : items;

    private static double AbsoluteDiff(double left, double right) => right - left;

    private static double? NullableAbsoluteDiff(double? left, double? right) =>
        left.HasValue && right.HasValue ? right.Value - left.Value : null;

    private static double? PercentDiff(double left, double right) =>
        left == 0 ? null : Math.Round(((right - left) / left) * 100, 2);

    private static double? NullablePercentDiff(double? left, double? right) =>
        left.HasValue && right.HasValue ? PercentDiff(left.Value, right.Value) : null;
}
