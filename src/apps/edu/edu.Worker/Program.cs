using Microsoft.Extensions.Hosting;
using Shared.Infra.Configuration;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services.Configure<HostOptions>(options => options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);

builder.Services.AddHostedService<EduWorker>();

var app = builder.Build();
await app.RunAsync();

public sealed class EduWorker : BackgroundService
{
    private readonly ILogger<EduWorker> _logger;
    public EduWorker(ILogger<EduWorker> logger) => _logger = logger;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Edu worker running.");
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
