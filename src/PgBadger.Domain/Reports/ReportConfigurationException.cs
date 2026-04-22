namespace PgBadger.Domain.Reports;

public sealed class ReportConfigurationException(string message) : InvalidOperationException(message);
