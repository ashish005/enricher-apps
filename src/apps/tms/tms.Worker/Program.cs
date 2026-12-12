using Microsoft.Extensions.Hosting;
using Shared.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "TmsWorker");
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);

builder.Services.AddHostedService<TmsWorker>();

var app = builder.Build();
await app.RunAsync();
