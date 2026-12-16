using Microsoft.Extensions.Hosting;
using Shared.Worker;
using Edu.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "EduWorker");
builder.Services.RegisterEduInfraDbContext(builder.Configuration);
builder.Services.RegisterEduBalServices(builder.Configuration);

builder.Services.AddHostedService<EduWorker>();
builder.Services.AddHostedService<EduSeedProcessorWorker>();

var app = builder.Build();
await app.RunAsync();
