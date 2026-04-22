using System.Text.Json;
using PgBadger.Domain.Reports;

namespace PgBadger.Application.Interfaces;

public interface IPgBadgerReportReader
{
    IReadOnlyCollection<string> SourceNames { get; }

    ReportSourceStatus GetStatus(string source);

    Task<JsonDocument> ReadReportAsync(string source, CancellationToken cancellationToken);
}
