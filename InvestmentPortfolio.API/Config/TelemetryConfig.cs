using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using System.Diagnostics;
using OpenTelemetry;

namespace InvestmentPortfolio.API.Config;

public static class TelemetryConfig
{
    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        // In-memory exporter for dev only
        var inMemoryExporter = new InMemoryTraceExporter();
        services.AddSingleton(inMemoryExporter);

        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("InvestmentPortfolio.API", "1.0.0"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation(o =>
                    {
                        o.RecordException = true;
                        o.Filter = ctx =>
                        {
                            var path = ctx.Request.Path;
                            return !(
                                path.StartsWithSegments("/health") ||
                                path.StartsWithSegments("/metrics") ||
                                path.StartsWithSegments("/telemetry")
                            );
                        };
                    })
                    .AddHttpClientInstrumentation(o => o.RecordException = true)
                    .AddEntityFrameworkCoreInstrumentation()
                    .AddConsoleExporter()
                    .AddOtlpExporter();
                //.AddProcessor(new SimpleActivityExportProcessor(inMemoryExporter));
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter()
                    //.AddPrometheusExporter()
                    .AddConsoleExporter();
            });

        return services;
    }
}
