namespace PgBadger.Domain.Reports;

public sealed class ReportFileNotFoundException(string source, string reportPath)
    : FileNotFoundException($"Report file was not found for source '{source}': {reportPath}", reportPath)
{
    public string ReportSource { get; } = source;

    public string ReportPath { get; } = reportPath;
}
