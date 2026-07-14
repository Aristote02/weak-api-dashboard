using Shared.Contracts.Events;

namespace DataIngestor.Application.Abstractions.Services;

public interface IMessagePublisher
{
    Task PublishMeasurementAsync(MeasurementReceived measurement, string routingKey, CancellationToken cancellationToken);
}
