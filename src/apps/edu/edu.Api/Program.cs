using Shared.App;
var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();