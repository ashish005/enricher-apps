using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Shared.App;
using Shared.Infra.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services
    .AddOptions<IdentityAuthenticationOptions>()
    .BindConfiguration(IdentityAuthenticationOptions.SectionName)
    .Validate(o => !string.IsNullOrWhiteSpace(o.Authority), $"{IdentityAuthenticationOptions.SectionName}:Authority is required.")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), $"{IdentityAuthenticationOptions.SectionName}:Audience is required.")
    .ValidateOnStart();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddMemoryCache();
builder.Services.AddProblemDetails();
builder.Services.RegisterAppServices(builder.Configuration);

var authority = builder.Configuration[$"{IdentityAuthenticationOptions.SectionName}:Authority"];
var audience = builder.Configuration[$"{IdentityAuthenticationOptions.SectionName}:Audience"];

builder.Services
    .AddAuthentication(options => options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.Audience = audience;
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidateIssuer = true,
            ValidIssuer = authority,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapHealthChecks("/health").AllowAnonymous();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
