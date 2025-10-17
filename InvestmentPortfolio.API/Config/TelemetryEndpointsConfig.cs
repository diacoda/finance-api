using System.Diagnostics;

namespace InvestmentPortfolio.API.Config;

public static class TelemetryEndpointsConfig
{
    public static WebApplication MapTelemetryEndpoints(this WebApplication app)
    {
        var inMemoryExporter = app.Services.GetRequiredService<InMemoryTraceExporter>();

        app.MapGet("/telemetry/traces", () =>
        {
            var last = inMemoryExporter.Traces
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
                    a.Status,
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

        app.MapGet("/telemetry", () => Results.Content(TelemetryHtml, "text/html"));

        return app;
    }

    private const string TelemetryHtml = """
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
      <p><a href="/telemetry/traces">Raw JSON feed</a></p>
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
    """;
}
