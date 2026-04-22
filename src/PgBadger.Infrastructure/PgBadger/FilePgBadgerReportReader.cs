using System.Text.Json;
using PgBadger.Application.Interfaces;
using PgBadger.Domain.Reports;
using PgBadger.Infrastructure.Configuration;

namespace PgBadger.Infrastructure.PgBadger;

public sealed class FilePgBadgerReportReader(PgBadgerOptions options) : IPgBadgerReportReader
{
    private readonly IReadOnlyDictionary<string, string> _sourcePaths = BuildSourcePaths(options);

    public IReadOnlyCollection<string> SourceNames => _sourcePaths.Keys.ToArray();

    public ReportSourceStatus GetStatus(string source)
    {
        var reportPath = GetReportPath(source);

        return new ReportSourceStatus(
            SourceName: source,
            Exists: File.Exists(reportPath),
            ReportPath: reportPath,
            CheckedAt: DateTimeOffset.UtcNow);
    }

    public async Task<JsonDocument> ReadReportAsync(string source, CancellationToken cancellationToken)
    {
        var reportPath = GetReportPath(source);

        if (!File.Exists(reportPath))
        {
            throw new ReportFileNotFoundException(source, reportPath);
        }

        try
        {
            await using var stream = File.OpenRead(reportPath);
            return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        }
        catch (JsonException exception)
        {
            throw new InvalidReportFileException(source, exception.Message, exception);
        }
    }

    private string GetReportPath(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new SourceNotFoundException(source);
        }

        return _sourcePaths.TryGetValue(source, out var path)
            ? path
            : throw new SourceNotFoundException(source);
    }

    private static IReadOnlyDictionary<string, string> BuildSourcePaths(PgBadgerOptions options)
    {
        var sources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var source in options.Sources)
        {
            sources[source.Key] = ResolveReportPath(source.Value.ReportJsonPath);
        }

        if (sources.Count == 0 && !string.IsNullOrWhiteSpace(options.ReportJsonPath))
        {
            sources["default"] = ResolveReportPath(options.ReportJsonPath);
        }

        if (sources.Count == 0)
        {
            throw new ReportConfigurationException("Configure at least one PgBadger source in PgBadger:Sources.");
        }

        return sources;
    }

    private static string ResolveReportPath(string? configuredPath)
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            throw new ReportConfigurationException("Configure PgBadger:ReportJsonPath before starting the API.");
        }

        if (Path.IsPathRooted(configuredPath))
        {
            return Path.GetFullPath(configuredPath);
        }

        foreach (var basePath in GetCandidateBasePaths())
        {
            var candidatePath = Path.GetFullPath(Path.Combine(basePath, configuredPath));
            if (File.Exists(candidatePath))
            {
                return candidatePath;
            }
        }

        // Keep a deterministic path in error responses even when the file does not exist yet.
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, configuredPath));
    }

    private static IEnumerable<string> GetCandidateBasePaths()
    {
        var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var path in WalkAncestors(Directory.GetCurrentDirectory()).Concat(WalkAncestors(AppContext.BaseDirectory)))
        {
            if (seenPaths.Add(path))
            {
                yield return path;
            }
        }
    }

    private static IEnumerable<string> WalkAncestors(string startPath)
    {
        var directory = new DirectoryInfo(startPath);
        while (directory is not null)
        {
            yield return directory.FullName;
            directory = directory.Parent;
        }
    }
}
