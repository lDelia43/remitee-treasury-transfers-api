using System.Text.Json.Serialization;
using Treasury.Api.Errors;
using Treasury.Api.Mappings;
using Treasury.Api.OpenApi;
using Treasury.Application;
using Treasury.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

{
    // Strict: an amount has to be a JSON number, not a text such as "100.00".
    builder.Services.AddControllers()
        .AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);
    builder.Services.AddApiReference();
    builder.Services.AddInfrastructure().AddApplication();
    builder.Services.AddAutoMapper(cfg => cfg.AddProfile<TransferMappingProfile>());
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();
}

var app = builder.Build();

{
    app.UseExceptionHandler();
    app.MapControllers();
    app.MapApiReference();
    app.Run();
}
