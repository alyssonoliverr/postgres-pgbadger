using System.Text.Json;
using PgBadger.Application.DTOs;
using PgBadger.Domain.Reports;

namespace PgBadger.Api.Middleware;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (SourceNotFoundException exception)
        {
            logger.LogWarning(exception, "Requested source was not found: {Source}", exception.ReportSource);
            await WriteErrorAsync(
                context,
                StatusCodes.Status404NotFound,
                new ApiErrorResponse("Source not found", Source: exception.ReportSource));
        }
        catch (ReportFileNotFoundException exception)
        {
            logger.LogWarning(exception, "Configured report file was not found for source {Source}: {ReportPath}", exception.ReportSource, exception.ReportPath);
            await WriteErrorAsync(
                context,
                StatusCodes.Status404NotFound,
                new ApiErrorResponse("Report file not found", Source: exception.ReportSource, Path: exception.ReportPath));
        }
        catch (InvalidReportFileException exception)
        {
            logger.LogWarning(exception, "Configured pgBadger report for source {Source} is not valid JSON.", exception.ReportSource);
            await WriteErrorAsync(
                context,
                StatusCodes.Status422UnprocessableEntity,
                new ApiErrorResponse("Invalid report file", Source: exception.ReportSource, Details: exception.Details));
        }
        catch (ReportConfigurationException exception)
        {
            logger.LogError(exception, "Report source is not configured correctly.");
            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                new ApiErrorResponse("Report source configuration error", Details: exception.Message));
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, ApiErrorResponse error)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(error, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}
