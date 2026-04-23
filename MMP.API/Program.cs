using MMP.API.Middleware;
using MMP.Logging.Configuration;
using MMP.Logging.Extensions;
using Serilog;
using MMP.Infrastructure.Extensions;
using MMP.Infrastructure.Middleware;

// Bootstrap Serilog FIRST (before host build, so startup errors are captured)
LoggingConfiguration.ConfigureSerilog(
    logDirectory: "logs",
    minimumLevel: Serilog.Events.LogEventLevel.Information);

try
{
    Log.Information("MMP API starting up");

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddMmpInfrastructure();
    builder.Services.AddMmpLogging();
    // Register IAppLogger<T>  // ... rest of your services

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();
    //app.UseMmpExceptionHandling(); 
    app.UseMiddleware<ExceptionMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "MMP API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();   // Always flush on shutdown
}

