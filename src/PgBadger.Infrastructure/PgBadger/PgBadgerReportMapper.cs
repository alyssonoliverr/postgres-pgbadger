using System.Text.Json;
using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;

namespace PgBadger.Infrastructure.PgBadger;

public sealed class PgBadgerReportMapper : IPgBadgerReportMapper
{
    public MetricsOverviewResponse MapOverview(string source, JsonElement reportRoot, double thresholdMs)
    {
        var overallStat = reportRoot.GetObjectProperty("overall_stat");
        var postgresStat = overallStat?.GetObjectProperty("postgres");

        var totalQueries = postgresStat?.GetInt64Property("queries_number")
            ?? overallStat?.GetInt64Property("queries_number")
            ?? 0;
        var totalErrors = postgresStat?.GetInt64Property("errors_number")
            ?? overallStat?.GetInt64Property("errors_number")
            ?? 0;
        var totalQueryDuration = postgresStat
            ?.GetObjectProperty("queries_duration")
            ?.GetDoubleProperty("execute") ?? 0;
        var slowQueries = MapSlowQueries(reportRoot, thresholdMs);

        return new MetricsOverviewResponse(
            Source: source,
            TotalQueries: totalQueries,
            TotalErrors: totalErrors,
            TotalConnections: reportRoot.GetObjectProperty("connection_info")?.GetObjectProperty("postgres")?.GetInt64Property("count") ?? 0,
            TotalSessions: reportRoot.GetObjectProperty("session_info")?.GetObjectProperty("postgres")?.GetInt64Property("count") ?? 0,
            SlowQuerySampleCount: slowQueries.Count,
            SlowestQueryDurationMs: slowQueries.FirstOrDefault()?.DurationMs ?? 0,
            AverageQueryDurationMs: totalQueries > 0 ? totalQueryDuration / totalQueries : null,
            ReportPeriod: new ReportPeriodResponse(
                FirstLogAt: postgresStat?.GetDateTimeProperty("first_log_ts"),
                LastLogAt: postgresStat?.GetDateTimeProperty("last_log_ts")));
    }

    public IReadOnlyList<ErrorMetricResponse> MapErrors(JsonElement reportRoot)
    {
        var errorInfo = reportRoot.GetObjectProperty("error_info");
        if (errorInfo is null)
        {
            return [];
        }

        var errors = new List<ErrorMetricResponse>();

        foreach (var source in errorInfo.Value.EnumerateObject())
        {
            if (source.Value.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            foreach (var errorGroup in source.Value.EnumerateObject())
            {
                var payload = errorGroup.Value;
                if (payload.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                errors.Add(new ErrorMetricResponse(
                    Message: errorGroup.Name,
                    Count: payload.GetInt64Property("count") ?? 0,
                    Examples: ReadStringArray(payload.GetPropertyOrNull("error"), 3)));
            }
        }

        return errors
            .OrderByDescending(error => error.Count)
            .ThenBy(error => error.Message, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public IReadOnlyList<SlowQueryMetricResponse> MapSlowQueries(JsonElement reportRoot, double thresholdMs)
    {
        var topSlowest = reportRoot.GetObjectProperty("top_slowest");
        if (topSlowest is null)
        {
            return [];
        }

        var queries = new List<SlowQueryMetricResponse>();

        foreach (var source in topSlowest.Value.EnumerateObject())
        {
            if (source.Value.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            var rank = 1;
            foreach (var item in source.Value.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                var durationMs = item.GetArrayDouble(0) ?? 0;
                if (durationMs < thresholdMs)
                {
                    continue;
                }

                queries.Add(new SlowQueryMetricResponse(
                    Rank: rank++,
                    DurationMs: durationMs,
                    ExecutedAt: item.GetArrayDateTime(1),
                    Database: item.GetArrayString(3),
                    User: item.GetArrayString(4),
                    Application: item.GetArrayString(6),
                    Client: item.GetArrayString(5),
                    Query: item.GetArrayString(2) ?? string.Empty));
            }
        }

        var orderedQueries = queries
            .OrderByDescending(query => query.DurationMs)
            .ToArray();

        return orderedQueries
            .Select((query, index) => query with { Rank = index + 1 })
            .ToArray();
    }

    private static IReadOnlyList<string> ReadStringArray(JsonElement? element, int? take = null)
    {
        if (element is null || element.Value.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var values = element.Value
            .EnumerateArray()
            .Select(value => value.GetStringValue())
            .Where(value => value is not null)
            .Select(value => value!)
            .Where(value => !string.IsNullOrWhiteSpace(value));

        return (take is null ? values : values.Take(take.Value)).ToArray();
    }

}
