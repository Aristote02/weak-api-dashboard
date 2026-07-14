using Shared.Contracts.Events;

namespace DataProcessor.Application.Abstractions.Services;

public interface IMeasurementProcessingService
{
    Task ProcessAsync(MeasurementReceived measurement, string rawPayload, CancellationToken cancellationToken);
}
