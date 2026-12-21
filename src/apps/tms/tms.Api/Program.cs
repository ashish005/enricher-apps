using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Shared.App;

var builder = WebApplication.CreateBuilder(args);

// Console logging at Debug level so _logger.LogDebug/LogTrace surface
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Entities carry bidirectional navigations; ignore cycles instead of DTO-projecting every read.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();
