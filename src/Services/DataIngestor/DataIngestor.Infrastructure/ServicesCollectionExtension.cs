using System.Text.Json;
using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Domain.Options;
using DataIngestor.Infrastructure.Clients.WeakApp;
using DataIngestor.Infrastructure.Services.Ingestion;
using DataIngestor.Infrastructure.Services.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace DataIngestor.Infrastructure;

public static class ServicesCollectionExtension
{
    private static readonly RefitSettings WeakApiRefitSettings = new()
    {
        ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        })
    };

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRefitClient<IWeakApiRefitClient>(WeakApiRefitSettings)
            .ConfigureHttpClient((provider, client) =>
            {
                var weakApiOptions = provider.GetRequiredService<IOptions<WeakApiOptions>>().Value;
                client.BaseAddress = new Uri(weakApiOptions.BaseUrl);
                client.DefaultRequestHeaders.Remove("X-Api-Key");
                client.DefaultRequestHeaders.Add("X-Api-Key", weakApiOptions.ApiKey);
            });

        services.AddSingleton<IWeakApiClient, WeakApiClient>();
        services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();
        services.AddHostedService<IngestionWorker>();

        return services;
    }
}
