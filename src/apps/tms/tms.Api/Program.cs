using Shared.App;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddDotEnvFiles(builder.Environment.ContentRootPath, builder.Environment.EnvironmentName);

builder.Services.RegisterAppServices(builder.Configuration, builder.Environment);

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
