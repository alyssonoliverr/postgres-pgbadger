using System.Net;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PgBadger.Tests.TestSupport;

namespace PgBadger.Tests.Api;

public sealed class PgBadgerApiEndpointTests
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/health/live")]
    public async Task HealthLive_ReturnsServiceStatus(string endpoint)
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(endpoint);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("status").GetString().Should().Be("ok");
        payload.RootElement.GetProperty("service").GetString().Should().Be("PgBadger.Api");
    }

    [Fact]
    public async Task HealthReady_WhenAllSourcesAreValid_Returns200()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("ready").GetBoolean().Should().BeTrue();
        payload.RootElement.GetProperty("status").GetString().Should().Be("ready");
        payload.RootElement.GetProperty("sources")[0].GetProperty("status").GetString().Should().Be("ready");
    }

    [Fact]
    public async Task HealthReady_WhenReportIsMissing_Returns503WithoutExposingPath()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        using var factory = CreateFactory(("source-a", missingPath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready");
        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        responseBody.Should().NotContain(missingPath);

        using var payload = JsonDocument.Parse(responseBody);
        payload.RootElement.GetProperty("ready").GetBoolean().Should().BeFalse();
        payload.RootElement.GetProperty("status").GetString().Should().Be("not_ready");
        payload.RootElement.GetProperty("sources")[0].GetProperty("status").GetString().Should().Be("missing");
    }

    [Fact]
    public async Task MetricsOverview_WithSource_ReturnsStableJsonObject()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/overview?source=source-a");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("source").GetString().Should().Be("source-a");
        payload.RootElement.GetProperty("totalQueries").GetInt64().Should().Be(2);
        payload.RootElement.GetProperty("slowQuerySampleCount").GetInt64().Should().Be(2);
        payload.RootElement.GetProperty("averageQueryDurationMs").GetDouble().Should().Be(1500.25);
    }

    [Fact]
    public async Task MetricsOverview_WhenThresholdIsNegative_Returns400()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/overview?source=source-a&thresholdMs=-1");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task MetricsErrors_WithLimit_ReturnsLimitedErrors()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/errors?source=source-a&limit=1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetArrayLength().Should().Be(1);
        payload.RootElement[0].GetProperty("message").GetString().Should().Be("ERROR: relation does not exist");
    }

    [Fact]
    public async Task MetricsErrors_WhenLimitIsZero_Returns400()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/errors?source=source-a&limit=0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task MetricsSlowQueries_WithThreshold_ReturnsFilteredQueries()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/slow-queries?source=source-a&thresholdMs=1500");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetArrayLength().Should().Be(1);
        payload.RootElement[0].GetProperty("rank").GetInt32().Should().Be(1);
    }

    [Fact]
    public async Task MetricsSlowQueries_WhenDateRangeIsInvalid_Returns400()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/metrics/slow-queries?source=source-a&from=2026-07-18T00:00:00Z&to=2026-07-17T00:00:00Z");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CompareOverview_ReturnsDiffBetweenSources()
    {
        using var baseline = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var optimized = new TemporaryReportFile(TestReportSamples.OptimizedReportJson);
        using var factory = CreateFactory(("baseline", baseline.FilePath), ("optimized", optimized.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/compare/overview?left=baseline&right=optimized");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("leftSource").GetString().Should().Be("baseline");
        payload.RootElement.GetProperty("rightSource").GetString().Should().Be("optimized");
        payload.RootElement.GetProperty("diff").GetProperty("totalErrorsAbsolute").GetDouble().Should().Be(-2);
    }

    [Fact]
    public async Task CompareErrors_WhenLimitIsInvalid_Returns400()
    {
        using var baseline = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var optimized = new TemporaryReportFile(TestReportSamples.OptimizedReportJson);
        using var factory = CreateFactory(("baseline", baseline.FilePath), ("optimized", optimized.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/compare/errors?left=baseline&right=optimized&limit=-1");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task MetricsOverview_WhenSourceIsMissing_Returns400()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/overview");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task MetricsOverview_WhenSourceDoesNotExist_ReturnsFriendly404()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.ValidReportJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/overview?source=source-x");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("error").GetString().Should().Be("Source not found");
        payload.RootElement.GetProperty("source").GetString().Should().Be("source-x");
    }

    [Fact]
    public async Task MetricsOverview_WhenReportFileIsMissing_ReturnsFriendly404()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        using var factory = CreateFactory(("source-a", missingPath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/overview?source=source-a");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("error").GetString().Should().Be("Report file not found");
        payload.RootElement.GetProperty("source").GetString().Should().Be("source-a");
    }

    [Fact]
    public async Task MetricsOverview_WhenJsonIsInvalid_ReturnsFriendly422()
    {
        using var reportFile = new TemporaryReportFile(TestReportSamples.InvalidJson);
        using var factory = CreateFactory(("source-a", reportFile.FilePath));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/metrics/overview?source=source-a");

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        payload.RootElement.GetProperty("error").GetString().Should().Be("Invalid report file");
        payload.RootElement.GetProperty("source").GetString().Should().Be("source-a");
    }

    private static WebApplicationFactory<Program> CreateFactory(params (string Source, string Path)[] sources)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Production");
                builder.ConfigureLogging(logging => logging.ClearProviders());
                builder.ConfigureAppConfiguration((_, configuration) =>
                {
                    configuration.Sources.Clear();
                    var values = new Dictionary<string, string?>
                    {
                        ["PgBadger:DefaultSlowQueryThresholdMs"] = "0"
                    };

                    foreach (var source in sources)
                    {
                        values[$"PgBadger:Sources:{source.Source}:ReportJsonPath"] = source.Path;
                    }

                    configuration.AddInMemoryCollection(values);
                });
            });
    }
}
