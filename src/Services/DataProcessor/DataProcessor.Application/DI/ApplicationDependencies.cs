using DataProcessor.Application.Abstractions.Repositories;
using DataProcessor.Application.Abstractions.Services;
using DataProcessor.Application.DTOs.Processing;
using DataProcessor.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DataProcessor.Application.DI;

public static class ApplicationDependencies
{
    public static IServiceCollection ConfigureApplication(this IServiceCollection services)
    {
        services.AddScoped<IMeasurementProcessingService, MeasurementProcessingService>();
        services.AddScoped<IProcessingStatsService, ProcessingStatsService>();

        return services;
    }
}
