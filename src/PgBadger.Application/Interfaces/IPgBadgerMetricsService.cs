using PgBadger.Application.DTOs;

namespace PgBadger.Application.Interfaces;

public interface IPgBadgerMetricsService
{
    Task<MetricsOverviewResponse> GetOverviewAsync(string source, MetricFilters filters, CancellationToken cancellationToken);

    Task<IReadOnlyList<ErrorMetricResponse>> GetErrorsAsync(string source, MetricFilters filters, CancellationToken cancellationToken);

    Task<IReadOnlyList<SlowQueryMetricResponse>> GetSlowQueriesAsync(string source, MetricFilters filters, CancellationToken cancellationToken);
}
