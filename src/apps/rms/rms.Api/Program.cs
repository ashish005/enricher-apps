using Shared.App;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);
builder.Services.RegisterRmsBalServices(builder.Configuration);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();
