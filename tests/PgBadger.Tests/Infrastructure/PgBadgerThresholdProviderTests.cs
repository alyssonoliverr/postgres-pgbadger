using FluentAssertions;
using PgBadger.Infrastructure.Configuration;
using PgBadger.Infrastructure.PgBadger;

namespace PgBadger.Tests.Infrastructure;

public sealed class PgBadgerThresholdProviderTests
{
    [Fact]
    public void GetSlowQueryThresholdMs_WhenQueryStringValueExists_UsesIt()
    {
        var provider = new PgBadgerThresholdProvider(new PgBadgerOptions { DefaultSlowQueryThresholdMs = 500 });

        provider.GetSlowQueryThresholdMs(250).Should().Be(250);
    }

    [Fact]
    public void GetSlowQueryThresholdMs_WhenQueryStringValueIsMissing_UsesConfiguredDefault()
    {
        var provider = new PgBadgerThresholdProvider(new PgBadgerOptions { DefaultSlowQueryThresholdMs = 500 });

        provider.GetSlowQueryThresholdMs(null).Should().Be(500);
    }
}
