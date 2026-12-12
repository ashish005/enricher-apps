using Shared.App;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();
