using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using FluentValidation;
using HealthChecks.UI.Client;
using InvestmentPortfolio.API;
using InvestmentPortfolio.API.Filters;
using InvestmentPortfolio.API.Middleware;
using InvestmentPortfolio.Application.Abstractions;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.Contracts.Validation;
using InvestmentPortfolio.Application.Features.Holdings.AddHolding;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.Services;
using InvestmentPortfolio.Domain.Pricing;
using InvestmentPortfolio.Infrastructure.Configuration;
using InvestmentPortfolio.Infrastructure.Data;
using InvestmentPortfolio.Infrastructure.Events;
using InvestmentPortfolio.Infrastructure.Health;
using InvestmentPortfolio.Infrastructure.Pricing;
using InvestmentPortfolio.Infrastructure.Queries;
using InvestmentPortfolio.Infrastructure.Repositories;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Enrichers.Span;
using Serilog.Events;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;

using System.Diagnostics;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .MinimumLevel.Information()
    .Enrich.WithProperty("Environment", "Development")
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithProcessId()
    .Enrich.WithThreadId()
    .Enrich.WithSpan()            // adds TraceId / SpanId from Activity/OpenTelemetry
    .WriteTo.Console()            // structured console logs
    .CreateLogger();


var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, cfg) =>
{
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext()
       .Enrich.WithSpan()
       .WriteTo.Console();
});

var exportedActivities = new List<Activity>();
// ---- OpenTelemetry ----
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r
        .AddService(serviceName: "InvestmentPortfolio.API",
                    serviceVersion: "1.0.0",
                    serviceInstanceId: Environment.MachineName))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation(o =>
            {
                o.RecordException = true;
                o.Filter = ctx =>
                    {
                        var path = ctx.Request.Path;
                        // Exclude health, metrics, and telemetry endpoints
                        if (path.StartsWithSegments("/health") ||
                            path.StartsWithSegments("/metrics") ||
                            path.StartsWithSegments("/telemetry"))
                        {
                            return false;
                        }
                        return true;
                    };
            })
            .AddHttpClientInstrumentation(o =>
            {
                o.RecordException = true;
                o.FilterHttpRequestMessage = _ => true;
            })
            .AddEntityFrameworkCoreInstrumentation()
            /*(o =>
            {
                o.SetDbStatementForText = true;
                o.SetDbStatementForStoredProcedure = true;
            })*/
#if DEBUG
            .AddConsoleExporter()
#endif
            .AddOtlpExporter()
            .AddInMemoryExporter(exportedActivities);
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            //.AddRuntimeInstrumentation()
            //.AddProcessInstrumentation()
            .AddHttpClientInstrumentation()
#if DEBUG
            .AddConsoleExporter()
#endif
            .AddOtlpExporter()
            .AddPrometheusExporter();
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var solutionRoot = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, ".."));
var dbAbsolutePath = DatabasePathResolver.ResolveAbsolutePath(builder.Configuration, solutionRoot);
Directory.CreateDirectory(Path.GetDirectoryName(dbAbsolutePath)!);

var connString = DatabasePathResolver.BuildSqliteConnectionString(dbAbsolutePath);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connString));

builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

builder.Services.AddScoped<IAccountReadService, AccountReadService>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddScoped<IValidator<AddHoldingCommand>, AddHoldingCommandValidator>();
builder.Services.AddScoped<AddHoldingCommandHandler>();

builder.Services.AddScoped<IValidator<CreateAccountRequest>, CreateAccountRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateAccountRequest>, UpdateAccountRequestValidator>();
builder.Services.AddScoped<IValidator<AddHoldingRequest>, AddHoldingRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateHoldingRequest>, UpdateHoldingRequestValidator>();

builder.Services.AddScoped(typeof(ValidateRequestFilter<>));


builder.Services.AddSingleton<IPriceProvider, InMemoryPriceProvider>();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("db", tags: new[] { "ready" })
    .AddCheck<PriceProviderHealthCheck>("price", tags: new[] { "ready" });

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV"; // v1, v1.1, etc.
    options.SubstituteApiVersionInUrl = true;
});

// Swagger must use the versioned provider
builder.Services.AddSwaggerGen();
builder.Services.ConfigureOptions<SwaggerVersioningOptions>();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
                                           .CreateLogger("GlobalException");
        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        var ex = feature?.Error ?? new Exception("Unknown error");
        await ProblemDetailsWriter.WriteAsync(context, ex, logger);
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
        foreach (var desc in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint($"/swagger/{desc.GroupName}/swagger.json", desc.GroupName.ToUpperInvariant());
        }
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Liveness: no checks, just HTTP 200 if app is alive
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

// Readiness: run checks tagged "ready" (DB + price provider)
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("ready"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapPrometheusScrapingEndpoint("/metrics");
app.MapGet("/telemetry/traces", () =>
{
    // Return the last 200 spans as simple JSON
    var last = exportedActivities
        .TakeLast(200)
        .Select(a => new
        {
            a.TraceId,
            a.SpanId,
            a.ParentSpanId,
            a.DisplayName,
            a.Kind,
            a.StartTimeUtc,
            DurationMs = a.Duration.TotalMilliseconds,
            Status = a.GetStatus().StatusCode.ToString(),
            Tags = a.Tags.ToDictionary(t => t.Key, t => t.Value),
            Events = a.Events.Select(e => new
            {
                e.Name,
                e.Timestamp,
                Attributes = e.Tags.ToDictionary(t => t.Key, t => t.Value)
            })
        });

    return Results.Json(last);
})
.WithName("OtelTraces")
.WithTags("telemetry");

// Minimal HTML viewer over the JSON feed
app.MapGet("/telemetry", () => Results.Content("""
<!doctype html>
<html>
<head>
  <meta charset="utf-8"/>
  <title>OTel Traces (last 200)</title>
  <style>
    body { font: 14px/1.35 system-ui, sans-serif; margin: 2rem; }
    table { border-collapse: collapse; width: 100%; }
    th, td { border-bottom: 1px solid #ddd; padding: .5rem; text-align: left; vertical-align: top; }
    code { background: #f6f8fa; padding: .1rem .3rem; border-radius: 3px; }
  </style>
</head>
<body>
  <h1>OTel Traces (last 200)</h1>
  <p>/telemetry/tracesJSON</a></p>
  <table id="tbl">
    <thead>
      <tr>
        <th>TraceId</th><th>SpanId</th><th>Name</th><th>Kind</th>
        <th>Start (UTC)</th><th>Dur (ms)</th><th>Status</th><th>Tags</th>
      </tr>
    </thead>
    <tbody></tbody>
  </table>
<script>
async function load() {
  const res = await fetch('/telemetry/traces');
  const data = await res.json();
  const tbody = document.querySelector('#tbl tbody');
  tbody.innerHTML = '';
  for (const s of data.reverse()) {
    const tr = document.createElement('tr');
    tr.innerHTML = `
      <td><code>${s.traceId}</code></td>
      <td><code>${s.spanId}</code></td>
      <td>${s.displayName}</td>
      <td>${s.kind}</td>
      <td>${new Date(s.startTimeUtc).toISOString()}</td>
      <td>${s.durationMs.toFixed(2)}</td>
      <td>${s.status}</td>
      <td><pre>${JSON.stringify(s.tags, null, 2)}</pre></td>`;
    tbody.appendChild(tr);
  }
}
load();
setInterval(load, 2000);
</script>
</body>
</html>
""", "text/html"));

app.MapControllers();
app.Run();
