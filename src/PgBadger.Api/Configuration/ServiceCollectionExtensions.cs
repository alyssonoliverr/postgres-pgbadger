using PgBadger.Application.Interfaces;
using PgBadger.Application.Services;
using PgBadger.Infrastructure.Configuration;
using PgBadger.Infrastructure.PgBadger;

namespace PgBadger.Api.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPgBadgerApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<PgBadgerOptions>(
            configuration.GetSection(PgBadgerOptions.SectionName));

        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<PgBadgerOptions>>().Value);

        services.AddSingleton<IPgBadgerReportReader, FilePgBadgerReportReader>();
        services.AddSingleton<IPgBadgerReportMapper, PgBadgerReportMapper>();
        services.AddSingleton<IPgBadgerThresholdProvider, PgBadgerThresholdProvider>();
        services.AddScoped<IPgBadgerMetricsService, PgBadgerMetricsService>();
        services.AddScoped<IPgBadgerComparisonService, PgBadgerComparisonService>();
        services.AddScoped<ReportHealthService>();

        return services;
    }
}
