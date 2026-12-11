using Microsoft.AspNetCore.Builder;

public static partial class DependencyInjection
{
    public static void AddCoreBuilder(this IApplicationBuilder app)
    {
        IWebHostEnvironment env = app.Environment;

        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseDeveloperExceptionPage();
        }
        else
        {
            //app.Logger.LogInformation("Adding non-Development middleware...");
            app.UseHsts();
        }

        app.UseHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                var result = new
                {
                    status = report.Status.ToString(),
                    errors = report.Entries.Select(e => new
                    {
                        key = e.Key,
                        value = Enum.GetName(typeof(HealthStatus), e.Value.Status)
                    })
                };
                context.Response.ContentType = MediaTypeNames.Application.Json;
                await context.Response.WriteAsync(JsonConvert.SerializeObject(result));
            }
        });

        // ✅ Allow preflight OPTIONS to skip authentication
        app.Use(async (context, next) =>
        {
            if (context.Request.Method == HttpMethods.Options)
            {
                context.Response.StatusCode = StatusCodes.Status204NoContent;
                return;
            }
            await next(context);
        });

        app.UseHttpsRedirection();
        app.MapHealthChecks("/health").AllowAnonymous();

        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }
}