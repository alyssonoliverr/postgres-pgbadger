namespace PgBadger.Application.Interfaces;

public interface IPgBadgerThresholdProvider
{
    double GetSlowQueryThresholdMs(double? requestedThresholdMs);
}
