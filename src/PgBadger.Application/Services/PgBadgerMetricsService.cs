using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;

namespace PgBadger.Application.Services;

public sealed class PgBadgerMetricsService(
    IPgBadgerReportReader reportReader,
    IPgBadgerReportMapper reportMapper,
    IPgBadgerThresholdProvider thresholdProvider) : IPgBadgerMetricsService
{
    public async Task<MetricsOverviewResponse> GetOverviewAsync(string source, MetricFilters filters, CancellationToken cancellationToken)
    {
        using var report = await reportReader.ReadReportAsync(source, cancellationToken);
        return reportMapper.MapOverview(source, report.RootElement, thresholdProvider.GetSlowQueryThresholdMs(filters.ThresholdMs));
    }

    public async Task<IReadOnlyList<ErrorMetricResponse>> GetErrorsAsync(string source, MetricFilters filters, CancellationToken cancellationToken)
    {
        using var report = await reportReader.ReadReportAsync(source, cancellationToken);
        return ApplyLimit(reportMapper.MapErrors(report.RootElement), filters.Limit);
    }

    public async Task<IReadOnlyList<SlowQueryMetricResponse>> GetSlowQueriesAsync(string source, MetricFilters filters, CancellationToken cancellationToken)
    {
        using var report = await reportReader.ReadReportAsync(source, cancellationToken);
        var thresholdMs = thresholdProvider.GetSlowQueryThresholdMs(filters.ThresholdMs);
        var queries = reportMapper.MapSlowQueries(report.RootElement, thresholdMs);
        queries = ApplyDateRange(queries, filters.From, filters.To);
        return ApplyLimit(queries, filters.Limit);
    }

    private static IReadOnlyList<T> ApplyLimit<T>(IReadOnlyList<T> items, int? limit)
    {
        return limit is > 0 ? items.Take(limit.Value).ToArray() : items;
    }

    private static IReadOnlyList<SlowQueryMetricResponse> ApplyDateRange(
        IReadOnlyList<SlowQueryMetricResponse> queries,
        DateTime? from,
        DateTime? to)
    {
        return queries
            .Where(query => from is null || query.ExecutedAt is null || query.ExecutedAt >= from)
            .Where(query => to is null || query.ExecutedAt is null || query.ExecutedAt <= to)
            .ToArray();
    }
}
