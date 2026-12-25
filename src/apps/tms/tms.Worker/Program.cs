using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Worker;
using TMS.BAL.Services.OutboxHandlers;
using TMS.Worker.Handlers;
using TMS.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

// Console logging at Debug level so _logger.LogDebug/LogTrace surface
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "TmsWorker");
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

// Domain-event outbox handlers (consumed by the lease-based OutboxProcessor).
builder.Services.AddOutboxHandler<RentalAgreementStatusChangedHandler>();
builder.Services.AddOutboxHandler<LeaseInstallmentGeneratedHandler>();
builder.Services.AddOutboxHandler<DepositRefundQueuedHandler>();
builder.Services.AddOutboxHandler<TenantSeedHandler>();

builder.Services.AddHostedService<AccountSyncWorker>();
builder.Services.AddHostedService<InspectionSweepWorker>();
builder.Services.AddHostedService<NotificationDeliveryWorker>();
builder.Services.AddHostedService<PaymentSyncWorker>();
builder.Services.AddHostedService<PayoutWorker>();
builder.Services.AddHostedService<RentalAutomationWorker>();
builder.Services.AddHostedService<SyncWorker>();
builder.Services.AddHostedService<BranchSeedWorker>();

var app = builder.Build();
await app.RunAsync();