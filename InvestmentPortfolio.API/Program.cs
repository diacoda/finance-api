using System.Diagnostics;
using InvestmentPortfolio.API.Config;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilogLogging(builder.Configuration);
var exportedActivities = new List<Activity>();
builder.Services
    .AddApiDependencies(builder.Configuration, builder.Environment)
    .AddDatabase(builder.Configuration, builder.Environment)
    .AddTelemetry(builder.Configuration, builder.Environment)
    .AddSwaggerWithVersioning()
    .AddHealthChecksWithDependencies(builder.Configuration);

var app = builder.Build();

app.UseGlobalExceptionHandler();
app.UseSerilogRequestLogging();
app.UseSwaggerIfDevelopment();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapHealthChecksWithUI();
//app.MapTelemetryEndpoints();           // Dev-only telemetry UI
//app.MapPrometheusScrapingEndpoint();   // metrics
//app.UseOpenTelemetryPrometheusScrapingEndpoint();
app.MapControllers();
app.Run();
