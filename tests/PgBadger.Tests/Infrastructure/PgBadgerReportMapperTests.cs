using System.Text.Json;
using FluentAssertions;
using PgBadger.Infrastructure.PgBadger;
using PgBadger.Tests.TestSupport;

namespace PgBadger.Tests.Infrastructure;

public sealed class PgBadgerReportMapperTests
{
    private readonly PgBadgerReportMapper _mapper = new();

    [Fact]
    public void MapOverview_MapsStableApiResponse()
    {
        using var document = JsonDocument.Parse(TestReportSamples.ValidReportJson);

        var overview = _mapper.MapOverview("source-a", document.RootElement, thresholdMs: 0);

        overview.Source.Should().Be("source-a");
        overview.TotalQueries.Should().Be(2);
        overview.TotalErrors.Should().Be(3);
        overview.TotalConnections.Should().Be(4);
        overview.TotalSessions.Should().Be(2);
        overview.SlowQuerySampleCount.Should().Be(2);
        overview.SlowestQueryDurationMs.Should().Be(2000.5);
        overview.AverageQueryDurationMs.Should().Be(1500.25);
        overview.ReportPeriod.FirstLogAt.Should().NotBeNull();
    }

    [Fact]
    public void MapErrors_MapsSortedErrorMetricsWithoutExposingRawPgBadgerShape()
    {
        using var document = JsonDocument.Parse(TestReportSamples.ValidReportJson);

        var errors = _mapper.MapErrors(document.RootElement);

        errors.Should().ContainSingle();
        var error = errors[0];
        error.Message.Should().Be("ERROR: relation does not exist");
        error.Count.Should().Be(3);
        error.Examples.Should().HaveCount(3);
    }

    [Fact]
    public void MapSlowQueries_MapsSlowQueriesOrderedByDuration()
    {
        using var document = JsonDocument.Parse(TestReportSamples.ValidReportJson);

        var slowQueries = _mapper.MapSlowQueries(document.RootElement, thresholdMs: 0);

        slowQueries.Should().HaveCount(2);
        slowQueries[0].DurationMs.Should().Be(2000.5);
        slowQueries[0].Query.Should().Be("select pg_sleep(2);");
        slowQueries[1].DurationMs.Should().Be(1000);
    }

    [Fact]
    public void MapSlowQueries_AppliesThresholdAndRecalculatesRank()
    {
        using var document = JsonDocument.Parse(TestReportSamples.ValidReportJson);

        var slowQueries = _mapper.MapSlowQueries(document.RootElement, thresholdMs: 1500);

        slowQueries.Should().ContainSingle();
        slowQueries[0].Rank.Should().Be(1);
        slowQueries[0].DurationMs.Should().Be(2000.5);
    }
}
