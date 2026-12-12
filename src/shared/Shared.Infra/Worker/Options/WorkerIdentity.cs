namespace Shared.Infra.Worker;

public sealed class WorkerIdentity
{
    public string WorkerId { get; } = Guid.NewGuid().ToString();

    public string WorkerType { get; }

    public string MachineName { get; } = Environment.MachineName;

    public int ProcessId { get; } = Environment.ProcessId;

    public string Version { get; } = typeof(WorkerIdentity).Assembly.GetName().Version?.ToString() ?? "unknown";

    public string OwnerId => $"{MachineName}:{ProcessId}:{WorkerId}";

    public WorkerIdentity(string workerType)
    {
        WorkerType = workerType;
    }
}