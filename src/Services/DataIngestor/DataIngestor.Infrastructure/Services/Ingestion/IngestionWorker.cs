using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Domain.Options;
using DataIngestor.Infrastructure.Observability;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DataIngestor.Infrastructure.Services.Ingestion;

public sealed class IngestionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<IngestionOptions> _ingestionOptions;
    private readonly ILogger<IngestionWorker> _logger;

    public IngestionWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<IngestionOptions> ingestionOptions,
        ILogger<IngestionWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _ingestionOptions = ingestionOptions;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_ingestionOptions.Value.Enabled)
        {
            _logger.LogInformation("{Worker} is disabled via configuration.", nameof(IngestionWorker));
            return;
        }

        var pollingInterval = TimeSpan.FromSeconds(Math.Max(5, _ingestionOptions.Value.PollingIntervalSeconds));

        _logger.LogInformation(
            "{Worker} started with polling interval {PollingIntervalSeconds}s.",
            nameof(IngestionWorker),
            pollingInterval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var ingestionService = scope.ServiceProvider.GetRequiredService<IIngestionService>();
                var result = await ingestionService.IngestAsync(stoppingToken);
                IngestionMetrics.RecordSuccess(result);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                IngestionMetrics.RecordError();
                _logger.LogError(ex, "Error during scheduled ingestion.");
            }

            try
            {
                await Task.Delay(pollingInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("{Worker} stopped.", nameof(IngestionWorker));
    }
}
