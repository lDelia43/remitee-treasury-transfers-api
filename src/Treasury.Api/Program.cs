using Treasury.Api.Errors;
using Treasury.Api.Mappings;
using Treasury.Application;
using Treasury.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

{
    builder.Services.AddControllers();
    builder.Services.AddInfrastructure().AddApplication();
    builder.Services.AddAutoMapper(cfg => cfg.AddProfile<TransferMappingProfile>());
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();
}

var app = builder.Build();

{
    app.UseExceptionHandler();
    app.MapControllers();
    app.Run();
}
