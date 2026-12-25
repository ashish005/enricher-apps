using Microsoft.Extensions.Hosting;
using Shared.Worker;
using Edu.Worker.Handlers;
using Edu.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "EduWorker");
builder.Services.RegisterEduBalServices(builder.Configuration);

builder.Services.AddOutboxHandler<TenantSeedHandler>();

builder.Services.AddHostedService<BranchSeedWorker>();

var app = builder.Build();
await app.RunAsync();
