using System.Diagnostics;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Trace;

public class InMemoryTraceExporter : BaseExporter<Activity>
{
    private readonly List<Activity> _activities = new();

    public IReadOnlyList<Activity> Traces => _activities;

    public override ExportResult Export(in Batch<Activity> batch)
    {
        foreach (var activity in batch)
        {
            _activities.Add(activity);
        }
        return ExportResult.Success;
    }
}
