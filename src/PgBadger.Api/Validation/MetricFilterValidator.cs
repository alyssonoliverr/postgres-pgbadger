using PgBadger.Application.DTOs;

namespace PgBadger.Api.Validation;

public static class MetricFilterValidator
{
    public static ApiErrorResponse? Validate(
        int? limit = null,
        DateTime? from = null,
        DateTime? to = null,
        double? thresholdMs = null)
    {
        if (limit is <= 0)
        {
            return new ApiErrorResponse("Limit must be greater than zero");
        }

        if (thresholdMs is < 0)
        {
            return new ApiErrorResponse("Threshold must be greater than or equal to zero");
        }

        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return new ApiErrorResponse("The 'from' parameter must be earlier than or equal to 'to'");
        }

        return null;
    }
}
