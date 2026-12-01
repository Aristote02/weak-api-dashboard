using System.Text;
using System.Text.Json;
using DataProcessor.Application.Abstractions.Services;
using DataProcessor.Domain.Constants;
using DataProcessor.Infrastructure.Observability;
using DataProcessor.Domain.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts.Events;

namespace DataProcessor.Infrastructure.Services.Messaging;

public sealed class MeasurementConsumerWorker : BackgroundService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<ConnectionStringsOptions> _connectionStringsOptions;
    private readonly IOptions<ProcessingOptions> _processingOptions;
    private readonly ILogger<MeasurementConsumerWorker> _logger;

    public MeasurementConsumerWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<ConnectionStringsOptions> connectionStringsOptions,
        IOptions<ProcessingOptions> processingOptions,
        ILogger<MeasurementConsumerWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _connectionStringsOptions = connectionStringsOptions;
        _processingOptions = processingOptions;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_processingOptions.Value.Enabled)
        {
            _logger.LogInformation("{Worker} is disabled via configuration.", nameof(MeasurementConsumerWorker));
            return;
        }

        _logger.LogInformation("{Worker} started.", nameof(MeasurementConsumerWorker));

        while (!stoppingToken.IsCancellationRequested)
        {
            IConnection? connection = null;
            IModel? channel = null;

            try
            {
                var factory = new ConnectionFactory
                {
                    Uri = new Uri(_connectionStringsOptions.Value.RabbitMq),
                    DispatchConsumersAsync = true
                };

                connection = factory.CreateConnection();
                channel = connection.CreateModel();

                channel.BasicQos(0, _processingOptions.Value.PrefetchCount, false);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.Received += async (_, eventArgs) =>
                {
                    await HandleMessageAsync(channel, eventArgs, stoppingToken);
                };

                channel.BasicConsume(
                    queue: MessagingConstants.PersistQueueName,
                    autoAck: false,
                    consumer: consumer);

                await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RabbitMQ consumer disconnected. Retrying in 5 seconds.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            finally
            {
                channel?.Dispose();
                connection?.Dispose();
            }
        }

        _logger.LogInformation("{Worker} stopped.", nameof(MeasurementConsumerWorker));
    }

    private async Task HandleMessageAsync(IModel channel, BasicDeliverEventArgs eventArgs, CancellationToken stoppingToken)
    {
        try
        {
            var rawPayload = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
            var measurement = JsonSerializer.Deserialize<MeasurementReceived>(rawPayload, SerializerOptions);

            if (measurement is null)
            {
                _logger.LogWarning("Skipping message with empty payload.");
                channel.BasicAck(eventArgs.DeliveryTag, false);
                return;
            }

            await using var scope = _scopeFactory.CreateAsyncScope();
            var processingService = scope.ServiceProvider.GetRequiredService<IMeasurementProcessingService>();
            await processingService.ProcessAsync(measurement, rawPayload, stoppingToken);

            ProcessingMetrics.RecordProcessed();
            channel.BasicAck(eventArgs.DeliveryTag, false);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            channel.BasicNack(eventArgs.DeliveryTag, false, true);
        }
        catch (Exception ex)
        {
            ProcessingMetrics.RecordError();
            _logger.LogError(ex, "Failed to process measurement message.");
            channel.BasicNack(eventArgs.DeliveryTag, false, true);
        }
    }
}
