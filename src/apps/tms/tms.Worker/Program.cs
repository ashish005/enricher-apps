using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Shared.Worker;
using TMS.BAL.Services.OutboxHandlers;
using TMS.Worker.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterSharedWorkerServices(builder.Configuration, builder.Environment, "TmsWorker");
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

// Domain-event outbox handlers (consumed by the lease-based OutboxProcessor).
builder.Services.AddOutboxHandler<RentalAgreementStatusChangedHandler>();
builder.Services.AddOutboxHandler<LeaseInstallmentGeneratedHandler>();
builder.Services.AddOutboxHandler<DepositRefundQueuedHandler>();

builder.Services.AddHostedService<AccountSyncWorker>();
builder.Services.AddHostedService<InspectionSweepWorker>();
builder.Services.AddHostedService<NotificationDeliveryWorker>();
builder.Services.AddHostedService<PaymentSyncWorker>();
builder.Services.AddHostedService<PayoutWorker>();
builder.Services.AddHostedService<RentalAutomationWorker>();

var app = builder.Build();

app.MapHealthChecks("/health");

await app.RunAsync();
