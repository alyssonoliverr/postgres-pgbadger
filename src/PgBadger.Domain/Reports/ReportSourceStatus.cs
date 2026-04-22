namespace PgBadger.Domain.Reports;

public sealed record ReportSourceStatus(
    string SourceName,
    bool Exists,
    string ReportPath,
    DateTimeOffset CheckedAt);
