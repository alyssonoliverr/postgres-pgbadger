using PgBadger.Application.DTOs;

namespace PgBadger.Application.Interfaces;

public interface IPgBadgerComparisonService
{
    Task<CompareOverviewResponse> CompareOverviewAsync(string left, string right, MetricFilters filters, CancellationToken cancellationToken);

    Task<CompareErrorsResponse> CompareErrorsAsync(string left, string right, MetricFilters filters, CancellationToken cancellationToken);

    Task<CompareSlowQueriesResponse> CompareSlowQueriesAsync(string left, string right, MetricFilters filters, CancellationToken cancellationToken);
}
