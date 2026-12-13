using Microsoft.Extensions.Hosting;
using Shared.Worker;
using Tms.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "TmsWorker");
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

builder.Services.AddHostedService<BranchSyncWorker>();
builder.Services.AddHostedService<AutoSeedWorker>();
builder.Services.AddHostedService<AccountSyncWorker>();
builder.Services.AddHostedService<InspectionSweepWorker>();
builder.Services.AddHostedService<PayoutWorker>();
builder.Services.AddHostedService<PaymentSyncWorker>();
builder.Services.AddHostedService<RentalAutomationWorker>();
builder.Services.AddHostedService<NotificationDeliveryWorker>();

var app = builder.Build();
await app.RunAsync();
