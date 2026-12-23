using System.Text.Json.Serialization;
using Treasury.Api.Errors;
using Treasury.Api.Mappings;
using Treasury.Api.OpenApi;
using Treasury.Application;
using Treasury.Infrastructure;
using Treasury.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

{
    builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
        options.JsonSerializerOptions.RespectRequiredConstructorParameters = true;
    });
    builder.Services.AddApiReference();
    builder.Services.AddInfrastructure(builder.Configuration).AddApplication();
    builder.Services.AddAutoMapper(cfg => cfg.AddProfile<TransferMappingProfile>());
    builder.Services.AddErrorHandling();
}

var app = builder.Build();

{
    await DbSeeder.SeedAsync(app.Services);
    app.UseErrorHandling();
    app.MapControllers();
    app.MapApiReference();
    app.Run();
}
