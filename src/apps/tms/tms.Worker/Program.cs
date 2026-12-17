using Microsoft.Extensions.Hosting;
using Shared.Worker;
using TMS.Worker.Handlers;
using TMS.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "TmsWorker");
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);


builder.Services.AddOutboxHandler<TenantSeedHandler>();

builder.Services.AddHostedService<AccountSyncWorker>();
builder.Services.AddHostedService<InspectionSweepWorker>();
builder.Services.AddHostedService<NotificationDeliveryWorker>();
builder.Services.AddHostedService<PaymentSyncWorker>();
builder.Services.AddHostedService<PayoutWorker>();
builder.Services.AddHostedService<RentalAutomationWorker>();

var app = builder.Build();
await app.RunAsync();
