using System.Diagnostics;
using InvestmentPortfolio.API.Config;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Host.UseSerilogLogging(builder.Configuration);
var exportedActivities = new List<Activity>();
// Services
builder.Services
    .AddApiDependencies(builder.Configuration, builder.Environment)
    .AddDatabase(builder.Configuration, builder.Environment)
    .AddTelemetry(builder.Configuration, builder.Environment)
    .AddSwaggerWithVersioning()
    .AddHealthChecksWithDependencies(builder.Configuration);

var app = builder.Build();

// ---------------------------
// Middleware
// ---------------------------
app.UseGlobalExceptionHandler();
app.UseSerilogRequestLogging();
app.UseSwaggerIfDevelopment();
app.UseHttpsRedirection();
app.UseAuthorization();

// ---------------------------
// Endpoints
// ---------------------------
app.MapHealthChecksWithUI();
//app.MapTelemetryEndpoints();           // Dev-only telemetry UI
//app.MapPrometheusScrapingEndpoint();   // metrics
app.MapControllers();
app.Run();
