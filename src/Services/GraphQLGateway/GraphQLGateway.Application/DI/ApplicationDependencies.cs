using GraphQLGateway.Application.Abstractions.Services;
using GraphQLGateway.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQLGateway.Application.DI;

public static class ApplicationDependencies
{
    public static IServiceCollection ConfigureApplication(this IServiceCollection services)
    {
        services.AddScoped<IMeterReadingQueryService, MeterReadingQueryService>();

        return services;
    }
}
