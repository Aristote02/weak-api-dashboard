using DataProcessor.Application.Abstractions.Repositories;
using DataProcessor.Domain.Options;
using DataProcessor.Infrastructure.Data;
using DataProcessor.Infrastructure.Data.Repositories;
using DataProcessor.Infrastructure.Services.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataProcessor.Infrastructure;

public static class ServicesCollectionExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ProcessorDbContext>((provider, options) =>
        {
            var connectionStrings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<ConnectionStringsOptions>>().Value;
            options.UseNpgsql(connectionStrings.Postgres);
        });

        services.AddScoped<IMeterReadingRepository, MeterReadingRepository>();
        services.AddHostedService<MeasurementConsumerWorker>();

        return services;
    }
}
