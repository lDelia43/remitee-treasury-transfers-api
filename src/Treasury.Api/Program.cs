using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Treasury.Api.Configuration;
using Treasury.Api.Errors;
using Treasury.Api.Mappings;
using Treasury.Application;
using Treasury.Contracts.Common;
using Treasury.Infrastructure;
using Treasury.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

{
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            options.JsonSerializerOptions.RespectRequiredConstructorParameters = true;
        })
        .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(new ErrorResponse(
                "INVALID_REQUEST", "The body is not valid JSON, or a field is missing or has the wrong type.")));
    builder.Services.AddApiReference();
    builder.Services.AddInfrastructure(builder.Configuration).AddApplication();
    builder.Services.AddAutoMapper(cfg => cfg.AddProfile<TransferMappingProfile>());
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();
}

var app = builder.Build();

{
    await DbSeeder.SeedAsync(app.Services);
    app.UseExceptionHandler();
    app.MapControllers();
    app.MapGet("/health", () => new { status = "Healthy" }).ExcludeFromDescription();
    app.MapGet("/", () => Results.Redirect("/health")).ExcludeFromDescription();
    app.MapApiReference();
    app.Run();
}
