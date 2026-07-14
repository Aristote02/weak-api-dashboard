using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Application.DTOs.Ingestion;
using DataIngestor.Domain.Constants;
using DataIngestor.Domain.Contracts.Models.WeakApp;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace DataIngestor.Application.Services;

public sealed class IngestionService : IIngestionService
{
    private readonly IWeakApiClient _weakApiClient;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<IngestionService> _logger;

    public IngestionService(
        IWeakApiClient weakApiClient,
        IMessagePublisher messagePublisher,
        ILogger<IngestionService> logger)
    {
        _weakApiClient = weakApiClient;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task<IngestionResultDto> IngestAsync(CancellationToken cancellationToken)
    {
        var readings = await _weakApiClient.GetMeterReadingsAsync(cancellationToken);

        var publishedCount = 0;
        var skippedCount = 0;

        foreach (var reading in readings)
        {
            if (!TryCreateMeasurement(reading, out var measurement))
            {
                skippedCount++;
                continue;
            }

            var routingKey = CreateRoutingKey(measurement.Location);

            await _messagePublisher.PublishMeasurementAsync(measurement, routingKey, cancellationToken);
            publishedCount++;
        }

        _logger.LogInformation(
            "Ingestion completed. Fetched {FetchedCount}, published {PublishedCount}, skipped {SkippedCount}.",
            readings.Count,
            publishedCount,
            skippedCount);

        return new IngestionResultDto
        {
            FetchedCount = readings.Count,
            PublishedCount = publishedCount,
            SkippedCount = skippedCount,
            CompletedAt = DateTimeOffset.UtcNow
        };
    }

    private static bool TryCreateMeasurement(MeterReadingModel reading, out MeasurementReceived measurement)
    {
        if (string.IsNullOrWhiteSpace(reading.Id)
            || string.IsNullOrWhiteSpace(reading.Location)
            || string.IsNullOrWhiteSpace(reading.Type))
        {
            measurement = default!;
            return false;
        }

        measurement = new MeasurementReceived(
            reading.Id.Trim(),
            reading.Location.Trim(),
            reading.Type.Trim(),
            reading.Value,
            reading.RecordedAt);

        return true;
    }

    public static string CreateRoutingKey(string location)
    {
        var normalized = new string(location.Trim().ToLowerInvariant()
                .Select(character => char.IsLetterOrDigit(character) ? character : '.')
                .ToArray());

        while (normalized.Contains("..", StringComparison.Ordinal))
        {
            normalized = normalized.Replace("..", ".", StringComparison.Ordinal);
        }

        normalized = normalized.Trim('.');

        return string.IsNullOrWhiteSpace(normalized)
            ? MessagingConstants.RoutingKeyPrefix
            : $"{MessagingConstants.RoutingKeyPrefix}.{normalized}";
    }
}
