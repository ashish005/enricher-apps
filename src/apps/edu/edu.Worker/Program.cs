using Microsoft.Extensions.Hosting;
using Shared.Worker;
using Edu.Worker.Handlers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "EduWorker");
builder.Services.RegisterEduInfraDbContext(builder.Configuration);
builder.Services.RegisterEduBalServices(builder.Configuration);

builder.Services.AddOutboxHandler<EduSeedHandler>();

var app = builder.Build();
await app.RunAsync();
