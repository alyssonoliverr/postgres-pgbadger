namespace PgBadger.Application.DTOs;

public sealed record ApiErrorResponse(
    string Error,
    string? Source = null,
    string? Path = null,
    string? Details = null);
