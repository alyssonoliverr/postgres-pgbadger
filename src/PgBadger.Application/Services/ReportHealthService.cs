using System.Text.Json;
using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;
using PgBadger.Domain.Reports;

namespace PgBadger.Application.Services;

public sealed class ReportHealthService(IPgBadgerReportReader reportReader)
{
    public HealthResponse GetLiveness()
    {
        return new HealthResponse(
            Status: "ok",
            Service: "PgBadger.Api",
            Timestamp: DateTimeOffset.UtcNow);
    }

    public async Task<ReadinessHealthResponse> GetReadinessAsync(CancellationToken cancellationToken)
    {
        var sources = new List<ReportSourceHealthResponse>();

        foreach (var source in reportReader.SourceNames.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
        {
            sources.Add(await ValidateSourceAsync(source, cancellationToken));
        }

        var ready = sources.Count > 0
            && sources.All(source => string.Equals(source.Status, "ready", StringComparison.Ordinal));

        return new ReadinessHealthResponse(
            Ready: ready,
            Status: ready ? "ready" : "not_ready",
            Service: "PgBadger.Api",
            Timestamp: DateTimeOffset.UtcNow,
            Sources: sources);
    }

    private async Task<ReportSourceHealthResponse> ValidateSourceAsync(
        string source,
        CancellationToken cancellationToken)
    {
        try
        {
            using var report = await reportReader.ReadReportAsync(source, cancellationToken);

            if (!HasSupportedStructure(report.RootElement))
            {
                return new ReportSourceHealthResponse(
                    Source: source,
                    Status: "invalid",
                    Error: "Report does not contain the expected pgBadger structure");
            }

            return new ReportSourceHealthResponse(
                Source: source,
                Status: "ready");
        }
        catch (ReportFileNotFoundException)
        {
            return new ReportSourceHealthResponse(
                Source: source,
                Status: "missing",
                Error: "Report file not found");
        }
        catch (InvalidReportFileException)
        {
            return new ReportSourceHealthResponse(
                Source: source,
                Status: "invalid",
                Error: "Report file is not valid JSON");
        }
        catch (UnauthorizedAccessException)
        {
            return new ReportSourceHealthResponse(
                Source: source,
                Status: "unavailable",
                Error: "Report file cannot be accessed");
        }
        catch (IOException)
        {
            return new ReportSourceHealthResponse(
                Source: source,
                Status: "unavailable",
                Error: "Report file could not be read");
        }
    }

    private static bool HasSupportedStructure(JsonElement root)
    {
        return root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("overall_stat", out var overallStat)
            && overallStat.ValueKind == JsonValueKind.Object;
    }
}
