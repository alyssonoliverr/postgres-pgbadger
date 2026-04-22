namespace PgBadger.Domain.Reports;

public sealed class InvalidReportFileException(string source, string details, Exception innerException)
    : InvalidOperationException($"Invalid report file for source '{source}': {details}", innerException)
{
    public string ReportSource { get; } = source;

    public string Details { get; } = details;
}
