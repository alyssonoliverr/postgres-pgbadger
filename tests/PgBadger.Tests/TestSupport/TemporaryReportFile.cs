namespace PgBadger.Tests.TestSupport;

internal sealed class TemporaryReportFile : IDisposable
{
    public TemporaryReportFile(string content)
    {
        DirectoryPath = Path.Combine(Path.GetTempPath(), $"pgbadger-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(DirectoryPath);

        FilePath = Path.Combine(DirectoryPath, "report.json");
        File.WriteAllText(FilePath, content);
    }

    public string DirectoryPath { get; }

    public string FilePath { get; }

    public void Dispose()
    {
        if (Directory.Exists(DirectoryPath))
        {
            Directory.Delete(DirectoryPath, recursive: true);
        }
    }
}
