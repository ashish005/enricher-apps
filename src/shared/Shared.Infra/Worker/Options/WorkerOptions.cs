namespace Shared.Infra.Worker;

public class WorkerOptions
{
    public TimeSpan InitialDelay { get; set; } = TimeSpan.FromSeconds(5);
    public int MaxConsecutiveFailures { get; set; } = 2;
    public double MaxBackoffMultiplier { get; set; } = 8.0;
    public int MaxDelayMs { get; set; } = 60000; // 1 minute max delay
    public int MaxJitterMs { get; set; } = 1000; // 1 second jitter
}