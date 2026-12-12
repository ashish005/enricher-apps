using Microsoft.Extensions.Hosting;
using Shared.Infra;
using Shared.Infra.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services.Configure<HostOptions>(options => options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
builder.Services.AddSingleton(new WorkerIdentity("Scheduler"));
builder.Services.AddScoped<ISystemContextInitializer, SystemContextInitializer>();

builder.Services.AddHostedService<TmsWorker>();
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);

var app = builder.Build();
await app.RunAsync();
