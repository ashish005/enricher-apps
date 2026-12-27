using Microsoft.Extensions.Hosting;
using Shared.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "EduWorker");
builder.Services.RegisterEduBalServices(builder.Configuration);

builder.Services.AddHostedService<BranchSeedWorker>();

var app = builder.Build();
await app.RunAsync();
