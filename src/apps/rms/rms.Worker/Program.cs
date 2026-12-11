using Microsoft.Extensions.Hosting;
using Shared.Infra.Configuration;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services.Configure<HostOptions>(options => options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);

builder.Services.AddHostedService<RmsWorker>();

var app = builder.Build();
await app.RunAsync();

public sealed class RmsWorker : BackgroundService
{
    private readonly ILogger<RmsWorker> _logger;
    public RmsWorker(ILogger<RmsWorker> logger) => _logger = logger;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("rms^A worker running.");
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
