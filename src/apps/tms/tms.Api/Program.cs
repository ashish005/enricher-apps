using Shared.App;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);
builder.Services.RegisterTmsInfraDbContext(builder.Configuration);
builder.Services.RegisterTmsBalServices(builder.Configuration);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();
