using Microsoft.Extensions.Hosting;
using Shared.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "EduWorker");
builder.Services.RegisterEduInfraDbContext(builder.Configuration);

builder.Services.AddHostedService<EduWorker>();

var app = builder.Build();
await app.RunAsync();
