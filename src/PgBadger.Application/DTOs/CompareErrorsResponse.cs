namespace PgBadger.Application.DTOs;

public sealed record CompareErrorsResponse(
    string LeftSource,
    string RightSource,
    IReadOnlyList<ComparedErrorMetricResponse> Items);

public sealed record ComparedErrorMetricResponse(
    string Message,
    long LeftCount,
    long RightCount,
    long CountDiffAbsolute,
    double? CountDiffPercent,
    IReadOnlyList<string> LeftExamples,
    IReadOnlyList<string> RightExamples);
