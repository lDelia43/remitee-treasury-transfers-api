using System.Text.Json.Serialization;
using Scalar.AspNetCore;

namespace Treasury.Api.Configuration;

public static class ApiReference
{
    public static IServiceCollection AddApiReference(this IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Treasury Transfers API";
                document.Info.Description = ApiDescriptions.INTRODUCTION;
                return Task.CompletedTask;
            });

            options.AddSchemaTransformer((schema, context, _) =>
            {
                var type = context.JsonTypeInfo.Type;
                if (type == typeof(decimal) || type == typeof(decimal?))
                    schema.Format = "decimal";

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication MapApiReference(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.MapScalarApiReference(options => options
                .HideDeveloperTools()
                .DisableAgent()
                .DisableTelemetry());
        }

        return app;
    }
}
