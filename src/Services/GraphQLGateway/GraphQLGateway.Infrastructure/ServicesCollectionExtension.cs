using GraphQLGateway.Application.Abstractions.Repositories;
using GraphQLGateway.Domain.Options;
using GraphQLGateway.Infrastructure.Data;
using GraphQLGateway.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQLGateway.Infrastructure;

public static class ServicesCollectionExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GatewayDbContext>((provider, options) =>
        {
            var connectionStrings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<ConnectionStringsOptions>>().Value;
            options.UseNpgsql(connectionStrings.Postgres);
        });

        services.AddScoped<IMeterReadingRepository, MeterReadingRepository>();

        return services;
    }
}
