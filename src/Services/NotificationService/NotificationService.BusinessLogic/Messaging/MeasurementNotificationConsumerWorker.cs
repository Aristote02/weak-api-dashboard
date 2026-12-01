using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.BusinessLogic.Abstractions.Services;
using NotificationService.BusinessLogic.Constants;
using NotificationService.BusinessLogic.Observability;
using NotificationService.BusinessLogic.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts.Events;

namespace NotificationService.BusinessLogic.Messaging;

public sealed class MeasurementNotificationConsumerWorker : BackgroundService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<ConnectionStringsOptions> _connectionStringsOptions;
    private readonly IOptions<NotificationOptions> _notificationOptions;
    private readonly ILogger<MeasurementNotificationConsumerWorker> _logger;

    public MeasurementNotificationConsumerWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<ConnectionStringsOptions> connectionStringsOptions,
        IOptions<NotificationOptions> notificationOptions,
        ILogger<MeasurementNotificationConsumerWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _connectionStringsOptions = connectionStringsOptions;
        _notificationOptions = notificationOptions;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_notificationOptions.Value.Enabled)
        {
            _logger.LogInformation("{Worker} is disabled via configuration.", nameof(MeasurementNotificationConsumerWorker));
            return;
        }

        _logger.LogInformation("{Worker} started.", nameof(MeasurementNotificationConsumerWorker));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var connection = CreateConnection();
                using var channel = connection.CreateModel();

                channel.BasicQos(0, _notificationOptions.Value.PrefetchCount, false);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.Received += async (_, eventArgs) =>
                {
                    await HandleMessageAsync(channel, eventArgs, stoppingToken);
                };

                channel.BasicConsume(
                    queue: MessagingConstants.NotifyQueueName,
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
        }

        _logger.LogInformation("{Worker} stopped.", nameof(MeasurementNotificationConsumerWorker));
    }

    private IConnection CreateConnection()
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(_connectionStringsOptions.Value.RabbitMq),
            DispatchConsumersAsync = true
        };

        return factory.CreateConnection();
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
            var processingService = scope.ServiceProvider.GetRequiredService<INotificationProcessingService>();
            await processingService.ProcessMeasurementAsync(measurement, stoppingToken);

            NotificationMetrics.RecordSent();
            channel.BasicAck(eventArgs.DeliveryTag, false);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            channel.BasicNack(eventArgs.DeliveryTag, false, true);
        }
        catch (Exception ex)
        {
            NotificationMetrics.RecordError();
            _logger.LogError(ex, "Failed to process notification message.");
            channel.BasicNack(eventArgs.DeliveryTag, false, true);
        }
    }
}
