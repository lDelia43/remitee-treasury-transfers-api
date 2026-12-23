using System.Text.Json.Serialization;
using Scalar.AspNetCore;

namespace Treasury.Api.OpenApi;

public static class ApiReference
{
    public static IServiceCollection AddApiReference(this IServiceCollection services)
    {
        // The document reads these JSON options, which are not the ones the controllers use.
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Treasury Transfers API";
                return Task.CompletedTask;
            });

            // By default a decimal is described as a "double", which money must never be.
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

    /// <summary>Serves the document and Scalar, only in the Development environment.</summary>
    public static WebApplication MapApiReference(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            // Only the reference: no toolbar, no AI chat and no usage tracking.
            app.MapScalarApiReference(options => options
                .HideDeveloperTools()
                .DisableAgent()
                .DisableTelemetry());
        }

        return app;
    }
}
