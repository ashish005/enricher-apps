using Microsoft.Extensions.Hosting;
using Shared.Worker;
using RMS.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "RmsWorker");
builder.Services.RegisterRmsBalServices(builder.Configuration);

builder.Services.AddHostedService<RmsWorker>();

var app = builder.Build();
await app.RunAsync();
