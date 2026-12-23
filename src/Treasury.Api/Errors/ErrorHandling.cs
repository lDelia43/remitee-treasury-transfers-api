using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Treasury.Contracts.Common;

namespace Treasury.Api.Errors;

public static class ErrorHandling
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(ApiErrors.INVALID_REQUEST);
            options.SuppressMapClientErrors = true;
        });

        return services;
    }

    public static WebApplication UseErrorHandling(this WebApplication app)
    {
        app.UseStatusCodePages(context => WriteErrorNamedAfterStatus(context.HttpContext.Response));
        app.UseExceptionHandler();
        return app;
    }

    private static Task WriteErrorNamedAfterStatus(HttpResponse response)
    {
        var name = ReasonPhrases.GetReasonPhrase(response.StatusCode);
        return response.WriteAsJsonAsync(new ErrorResponse(name.ToUpperInvariant().Replace(' ', '_'), $"{name}."));
    }
}
