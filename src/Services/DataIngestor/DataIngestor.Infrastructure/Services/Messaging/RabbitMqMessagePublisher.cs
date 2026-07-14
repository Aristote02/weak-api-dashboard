using System.Text;
using System.Text.Json;
using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Domain.Constants;
using DataIngestor.Domain.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Shared.Contracts.Events;

namespace DataIngestor.Infrastructure.Services.Messaging;

public sealed class RabbitMqMessagePublisher : IMessagePublisher, IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IConnection _connection;
    private readonly ILogger<RabbitMqMessagePublisher> _logger;
    private readonly object _sync = new();

    public RabbitMqMessagePublisher(IOptions<ConnectionStringsOptions> options, ILogger<RabbitMqMessagePublisher> logger)
    {
        _logger = logger;
        var factory = new ConnectionFactory
        {
            Uri = new Uri(options.Value.RabbitMq),
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
    }

    public Task PublishMeasurementAsync(
        MeasurementReceived measurement,
        string routingKey,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var payload = JsonSerializer.Serialize(measurement, SerializerOptions);
        var body = Encoding.UTF8.GetBytes(payload);

        lock (_sync)
        {
            using var channel = _connection.CreateModel();

            var properties = channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            channel.BasicPublish(
                exchange: MessagingConstants.ExchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);
        }

        _logger.LogDebug(
            "Published measurement {MeterId} to exchange {Exchange} with routing key {RoutingKey}.",
            measurement.MeterId,
            MessagingConstants.ExchangeName,
            routingKey);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_connection.IsOpen)
        {
            _connection.Close();
        }

        _connection.Dispose();
    }
}
