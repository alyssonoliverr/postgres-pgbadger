using System.Text.Json;
using PgBadger.Application.DTOs;

namespace PgBadger.Application.Interfaces;

public interface IPgBadgerReportMapper
{
    MetricsOverviewResponse MapOverview(string source, JsonElement reportRoot, double thresholdMs);

    IReadOnlyList<ErrorMetricResponse> MapErrors(JsonElement reportRoot);

    IReadOnlyList<SlowQueryMetricResponse> MapSlowQueries(JsonElement reportRoot, double thresholdMs);
}
