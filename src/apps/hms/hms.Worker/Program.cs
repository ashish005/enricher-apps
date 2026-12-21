using Microsoft.Extensions.Hosting;
using Shared.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "HmsWorker");
builder.Services.RegisterHmsBalServices(builder.Configuration);

builder.Services.AddHostedService<HmsWorker>();

var app = builder.Build();
await app.RunAsync();
