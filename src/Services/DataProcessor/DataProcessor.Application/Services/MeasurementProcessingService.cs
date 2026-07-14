using DataProcessor.Application.Abstractions.Repositories;
using DataProcessor.Application.Abstractions.Services;
using DataProcessor.Domain.Entities;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace DataProcessor.Application.Services;

public sealed class MeasurementProcessingService : IMeasurementProcessingService
{
    private readonly IMeterReadingRepository _meterReadingRepository;
    private readonly ILogger<MeasurementProcessingService> _logger;

    public MeasurementProcessingService(
        IMeterReadingRepository meterReadingRepository,
        ILogger<MeasurementProcessingService> logger)
    {
        _meterReadingRepository = meterReadingRepository;
        _logger = logger;
    }

    public async Task ProcessAsync(
        MeasurementReceived measurement,
        string rawPayload,
        CancellationToken cancellationToken)
    {
        var reading = new MeterReading
        {
            Id = Guid.NewGuid(),
            ExternalId = measurement.MeterId,
            Location = measurement.Location,
            MeterType = measurement.Type,
            Value = measurement.Value,
            RecordedAt = measurement.RecordedAt,
            IngestedAt = DateTimeOffset.UtcNow,
            RawPayload = rawPayload
        };

        await _meterReadingRepository.AddAsync(reading, cancellationToken);

        _logger.LogInformation(
            "Persisted meter reading {MeterId} from {Location} recorded at {RecordedAt}.",
            measurement.MeterId,
            measurement.Location,
            measurement.RecordedAt);
    }
}
