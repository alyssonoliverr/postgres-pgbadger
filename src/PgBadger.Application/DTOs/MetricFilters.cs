namespace PgBadger.Application.DTOs;

public sealed record MetricFilters(
    int? Limit = null,
    DateTime? From = null,
    DateTime? To = null,
    double? ThresholdMs = null);
