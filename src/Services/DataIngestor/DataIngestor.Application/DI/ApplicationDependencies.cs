using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DataIngestor.Application.DI;

public static class ApplicationDependencies
{
    public static IServiceCollection ConfigureApplication(this IServiceCollection services)
    {
        services.AddScoped<IIngestionService, IngestionService>();

        return services;
    }
}
