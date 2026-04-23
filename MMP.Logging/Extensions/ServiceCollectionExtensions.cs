using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MMP.Logging.Abstractions;
using MMP.Logging.Implementations;
using Serilog;

namespace MMP.Logging.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers MMP.Logging into the DI container.
    /// Call LoggingConfiguration.ConfigureSerilog() BEFORE calling this.
    /// </summary>
    public static IServiceCollection AddMmpLogging(this IServiceCollection services)
    {
        // Replace the default Microsoft logging with Serilog
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(dispose: true);
        });

        // Register our own IAppLogger<T> open generic
        services.AddSingleton(typeof(IAppLogger<>), typeof(SerilogAppLogger<>));

        return services;
    }
}