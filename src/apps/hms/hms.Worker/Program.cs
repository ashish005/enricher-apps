using Microsoft.Extensions.Hosting;
using Shared.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "HmsWorker");
builder.Services.RegisterHmsInfraDbContext(builder.Configuration);

builder.Services.AddHostedService<HmsWorker>();

var app = builder.Build();
await app.RunAsync();
