namespace PgBadger.Domain.Reports;

public sealed class SourceNotFoundException(string source)
    : KeyNotFoundException($"Source was not found: {source}")
{
    public string ReportSource { get; } = source;
}
