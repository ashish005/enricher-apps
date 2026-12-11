using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Shared.App;
using Shared.Infra.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services.RegisterAppServices(builder.Configuration);

var app = builder.Build();

app.AddCoreBuilder();
app.Run();