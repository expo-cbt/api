namespace ExpoCbtApi.Shared.Extensions;

/// <summary>
/// Swagger/OpenAPI configuration extensions
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Add Swagger/OpenAPI services
    /// </summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            // Include XML comments
            var xmlFile = Path.Combine(AppContext.BaseDirectory, "ExpoCbtApi.xml");
            if (File.Exists(xmlFile))
            {
                options.IncludeXmlComments(xmlFile);
            }
        });

        return services;
    }

    /// <summary>
    /// Use Swagger UI and OpenAPI documentation
    /// </summary>
    public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "ExpoCbtApi v1");
            options.RoutePrefix = "swagger";
            options.DisplayOperationId();
            options.DisplayRequestDuration();
        });

        return app;
    }
}
