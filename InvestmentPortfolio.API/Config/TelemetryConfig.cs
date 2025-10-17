using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using OpenTelemetry.Logs;
using System.Diagnostics;

namespace InvestmentPortfolio.API.Config;

public static class TelemetryConfig
{
    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        // In-memory exporter for dev only (optional)
        var inMemoryExporter = new InMemoryTraceExporter();
        services.AddSingleton(inMemoryExporter);

        var serviceName = "InvestmentPortfolio.API";
        var serviceVersion = "1.0.0";

        // Traces
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(serviceName, serviceVersion))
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
                    .AddOtlpExporter(o =>
                    {
                        o.Endpoint = new Uri("http://localhost:4317"); // Docker container hostname
                    })
                    .AddConsoleExporter();
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(o =>
                    {
                        o.Endpoint = new Uri("http://localhost:4317");
                    })
                    .AddPrometheusExporter(opt =>
                    {
                        opt.ScrapeEndpointPath = "http://+:5299/metrics/";
                    })
                    .AddConsoleExporter();
            });

        // Logs (captures ILogger, including Serilog)
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddOpenTelemetry(options =>
            {
                options.SetResourceBuilder(ResourceBuilder.CreateDefault()
                                    .AddService(serviceName, serviceVersion))
                       .AddOtlpExporter(o =>
                       {
                           o.Endpoint = new Uri("http://localhost:4317"); // Collector OTLP
                       });
            });
        });

        return services;
    }
}
