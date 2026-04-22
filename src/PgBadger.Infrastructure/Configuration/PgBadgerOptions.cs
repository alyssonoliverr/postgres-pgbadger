namespace PgBadger.Infrastructure.Configuration;

public sealed class PgBadgerOptions
{
    public const string SectionName = "PgBadger";

    public string? ReportJsonPath { get; init; }

    public double DefaultSlowQueryThresholdMs { get; init; } = 0;

    public Dictionary<string, PgBadgerSourceOptions> Sources { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class PgBadgerSourceOptions
{
    public string? ReportJsonPath { get; init; }
}
