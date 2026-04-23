using MMP.Core.Interfaces;
using MMP.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace MMP.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddMmpInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IExceptionLogger, ExceptionLogger>();
        return services;
    }
}