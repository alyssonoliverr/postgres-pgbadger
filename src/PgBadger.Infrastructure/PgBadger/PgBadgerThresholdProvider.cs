using PgBadger.Application.Interfaces;
using PgBadger.Infrastructure.Configuration;

namespace PgBadger.Infrastructure.PgBadger;

public sealed class PgBadgerThresholdProvider(PgBadgerOptions options) : IPgBadgerThresholdProvider
{
    public double GetSlowQueryThresholdMs(double? requestedThresholdMs)
    {
        if (requestedThresholdMs is >= 0)
        {
            return requestedThresholdMs.Value;
        }

        return Math.Max(0, options.DefaultSlowQueryThresholdMs);
    }
}
