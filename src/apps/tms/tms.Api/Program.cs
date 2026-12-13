using System.Text.Json.Serialization;
using Shared.App;

var builder = WebApplication.CreateBuilder(args);

// Entities carry bidirectional navigations; ignore cycles instead of DTO-projecting every read.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();
