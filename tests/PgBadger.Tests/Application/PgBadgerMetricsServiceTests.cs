using System.Text.Json;
using FluentAssertions;
using Moq;
using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;
using PgBadger.Application.Services;
using PgBadger.Tests.TestSupport;

namespace PgBadger.Tests.Application;

public sealed class PgBadgerMetricsServiceTests
{
    [Fact]
    public async Task GetOverviewAsync_ReadsSourceReportAndUsesMapper()
    {
        var expected = new MetricsOverviewResponse(
            Source: "source-a",
            TotalQueries: 2,
            TotalErrors: 1,
            TotalConnections: 3,
            TotalSessions: 4,
            SlowQuerySampleCount: 1,
            SlowestQueryDurationMs: 100,
            AverageQueryDurationMs: 50,
            ReportPeriod: new ReportPeriodResponse(null, null));
        using var document = JsonDocument.Parse(TestReportSamples.ValidReportJson);

        var reader = new Mock<IPgBadgerReportReader>();
        reader.Setup(instance => instance.ReadReportAsync("source-a", It.IsAny<CancellationToken>()))
            .ReturnsAsync(document);

        var mapper = new Mock<IPgBadgerReportMapper>();
        mapper.Setup(instance => instance.MapOverview("source-a", It.IsAny<JsonElement>(), 500))
            .Returns(expected);

        var thresholdProvider = new Mock<IPgBadgerThresholdProvider>();
        thresholdProvider.Setup(instance => instance.GetSlowQueryThresholdMs(500)).Returns(500);

        var service = new PgBadgerMetricsService(reader.Object, mapper.Object, thresholdProvider.Object);

        var result = await service.GetOverviewAsync("source-a", new MetricFilters(ThresholdMs: 500), CancellationToken.None);

        result.Should().BeSameAs(expected);
        reader.Verify(instance => instance.ReadReportAsync("source-a", It.IsAny<CancellationToken>()), Times.Once);
        mapper.Verify(instance => instance.MapOverview("source-a", It.IsAny<JsonElement>(), 500), Times.Once);
    }

    [Fact]
    public async Task GetErrorsAsync_AppliesLimit()
    {
        using var document = JsonDocument.Parse(TestReportSamples.ValidReportJson);
        var reader = new Mock<IPgBadgerReportReader>();
        reader.Setup(instance => instance.ReadReportAsync("source-a", It.IsAny<CancellationToken>()))
            .ReturnsAsync(document);

        var mapper = new Mock<IPgBadgerReportMapper>();
        mapper.Setup(instance => instance.MapErrors(It.IsAny<JsonElement>()))
            .Returns([
                new ErrorMetricResponse("one", 2, []),
                new ErrorMetricResponse("two", 1, [])
            ]);

        var thresholdProvider = new Mock<IPgBadgerThresholdProvider>();
        var service = new PgBadgerMetricsService(reader.Object, mapper.Object, thresholdProvider.Object);

        var result = await service.GetErrorsAsync("source-a", new MetricFilters(Limit: 1), CancellationToken.None);

        result.Should().ContainSingle();
        result[0].Message.Should().Be("one");
    }
}
