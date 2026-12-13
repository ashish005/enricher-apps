using Microsoft.Extensions.Hosting;
using Shared.Worker;
using Tms.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "TmsWorker");
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

builder.Services.AddHostedService<BranchSyncWorker>();
builder.Services.AddHostedService<AutoSeedWorker>();

var app = builder.Build();
await app.RunAsync();
