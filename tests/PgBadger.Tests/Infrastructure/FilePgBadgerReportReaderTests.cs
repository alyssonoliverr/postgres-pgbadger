using System.Text.Json;
using FluentAssertions;
using PgBadger.Domain.Reports;
using PgBadger.Infrastructure.Configuration;
using PgBadger.Infrastructure.PgBadger;
using PgBadger.Tests.TestSupport;

namespace PgBadger.Tests.Infrastructure;

public sealed class FilePgBadgerReportReaderTests
{
    [Fact]
    public async Task ReadReportAsync_WhenFileExists_ReturnsParsedJsonDocument()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        var reader = CreateReader("source-a", reportFile.FilePath);

        using var document = await reader.ReadReportAsync("source-a", CancellationToken.None);

        document.RootElement.GetProperty("overall_stat").ValueKind.Should().Be(JsonValueKind.Object);
    }

    [Fact]
    public async Task ReadReportAsync_WhenFileDoesNotExist_ThrowsFriendlyDomainException()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        var reader = CreateReader("source-a", missingPath);

        var act = () => reader.ReadReportAsync("source-a", CancellationToken.None);

        await act.Should().ThrowAsync<ReportFileNotFoundException>()
            .Where(exception => exception.ReportPath == missingPath && exception.ReportSource == "source-a");
    }

    [Fact]
    public async Task ReadReportAsync_WhenJsonIsInvalid_ThrowsJsonException()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.InvalidJson);
        var reader = CreateReader("source-a", reportFile.FilePath);

        var act = () => reader.ReadReportAsync("source-a", CancellationToken.None);

        await act.Should().ThrowAsync<InvalidReportFileException>()
            .Where(exception => exception.ReportSource == "source-a");
    }

    [Fact]
    public void GetStatus_WhenFileExists_ReturnsHealthySourceStatus()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        var reader = CreateReader("source-a", reportFile.FilePath);

        var status = reader.GetStatus("source-a");

        status.SourceName.Should().Be("source-a");
        status.Exists.Should().BeTrue();
        status.ReportPath.Should().Be(reportFile.FilePath);
    }

    [Fact]
    public async Task ReadReportAsync_WhenSourceDoesNotExist_ThrowsSourceNotFoundException()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        var reader = CreateReader("source-a", reportFile.FilePath);

        var act = () => reader.ReadReportAsync("missing", CancellationToken.None);

        await act.Should().ThrowAsync<SourceNotFoundException>()
            .Where(exception => exception.ReportSource == "missing");
    }

    private static FilePgBadgerReportReader CreateReader(string source, string reportPath)
    {
        return new FilePgBadgerReportReader(new PgBadgerOptions
        {
            Sources = new Dictionary<string, PgBadgerSourceOptions>
            {
                [source] = new() { ReportJsonPath = reportPath }
            }
        });
    }
}
