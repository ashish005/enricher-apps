using Shared.App;
var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);
builder.Services.RegisterEduInfraDbContext(builder.Configuration);
builder.Services.RegisterEduBalServices(builder.Configuration);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();
