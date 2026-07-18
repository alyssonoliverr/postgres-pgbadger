using FluentAssertions;
using Moq;
using PgBadger.Application.DTOs;
using PgBadger.Application.Interfaces;
using PgBadger.Application.Services;

namespace PgBadger.Tests.Application;

public sealed class PgBadgerComparisonServiceTests
{
    [Fact]
    public async Task CompareOverviewAsync_CalculatesAbsoluteAndPercentDiffs()
    {
        var metricsService = new Mock<IPgBadgerMetricsService>();
        metricsService.Setup(instance => instance.GetOverviewAsync("left", It.IsAny<MetricFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MetricsOverviewResponse(
                "left",
                TotalQueries: 10,
                TotalErrors: 2,
                TotalConnections: 4,
                TotalSessions: 2,
                SlowQuerySampleCount: 1,
                SlowestQueryDurationMs: 100,
                AverageQueryDurationMs: 50,
                ReportPeriod: new ReportPeriodResponse(null, null)));
        metricsService.Setup(instance => instance.GetOverviewAsync("right", It.IsAny<MetricFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MetricsOverviewResponse(
                "right",
                TotalQueries: 15,
                TotalErrors: 4,
                TotalConnections: 2,
                TotalSessions: 3,
                SlowQuerySampleCount: 2,
                SlowestQueryDurationMs: 150,
                AverageQueryDurationMs: 75,
                ReportPeriod: new ReportPeriodResponse(null, null)));

        var service = new PgBadgerComparisonService(metricsService.Object);

        var result = await service.CompareOverviewAsync("left", "right", new MetricFilters(), CancellationToken.None);

        result.Diff.TotalQueriesAbsolute.Should().Be(5);
        result.Diff.TotalQueriesPercent.Should().Be(50);
        result.Diff.TotalErrorsAbsolute.Should().Be(2);
        result.Diff.AverageQueryDurationMsAbsolute.Should().Be(25);
        result.Diff.AverageQueryDurationMsPercent.Should().Be(50);
    }

    [Fact]
    public async Task CompareErrorsAsync_OrdersByLargestDifferenceAndAppliesLimit()
    {
        var metricsService = new Mock<IPgBadgerMetricsService>();
        metricsService.Setup(instance => instance.GetErrorsAsync("left", It.IsAny<MetricFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new ErrorMetricResponse("small", 1, ["left small"]),
                new ErrorMetricResponse("large", 1, ["left large"])
            ]);
        metricsService.Setup(instance => instance.GetErrorsAsync("right", It.IsAny<MetricFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new ErrorMetricResponse("small", 2, ["right small"]),
                new ErrorMetricResponse("large", 10, ["right large"])
            ]);

        var service = new PgBadgerComparisonService(metricsService.Object);

        var result = await service.CompareErrorsAsync("left", "right", new MetricFilters(Limit: 1), CancellationToken.None);

        result.Items.Should().ContainSingle();
        result.Items[0].Message.Should().Be("large");
        result.Items[0].CountDiffAbsolute.Should().Be(9);
    }

    [Fact]
    public async Task CompareSlowQueriesAsync_AppliesLimitOnlyAfterCalculatingDiff()
    {
        var metricsService = new Mock<IPgBadgerMetricsService>();

        metricsService
            .Setup(instance => instance.GetSlowQueriesAsync(
                "left",
                It.Is<MetricFilters>(filters => filters.Limit == null),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                CreateSlowQuery(rank: 1, durationMs: 400),
                CreateSlowQuery(rank: 2, durationMs: 300),
                CreateSlowQuery(rank: 3, durationMs: 200),
                CreateSlowQuery(rank: 4, durationMs: 100)
            ]);

        metricsService
            .Setup(instance => instance.GetSlowQueriesAsync(
                "right",
                It.Is<MetricFilters>(filters => filters.Limit == null),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                CreateSlowQuery(rank: 1, durationMs: 250),
                CreateSlowQuery(rank: 2, durationMs: 150)
            ]);

        var service = new PgBadgerComparisonService(metricsService.Object);

        var result = await service.CompareSlowQueriesAsync(
            "left",
            "right",
            new MetricFilters(Limit: 1),
            CancellationToken.None);

        result.Left.Should().ContainSingle();
        result.Right.Should().ContainSingle();
        result.Diff.SlowQuerySampleCountAbsolute.Should().Be(-2);
        result.Diff.SlowQuerySampleCountPercent.Should().Be(-50);
    }

    private static SlowQueryMetricResponse CreateSlowQuery(int rank, double durationMs) =>
        new(
            Rank: rank,
            DurationMs: durationMs,
            ExecutedAt: null,
            Database: null,
            User: null,
            Application: null,
            Client: null,
            Query: "select 1;");
}
