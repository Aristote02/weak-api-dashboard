using Shared.Contracts.Events;

namespace NotificationService.BusinessLogic.Abstractions.Services;

public interface INotificationProcessingService
{
    Task ProcessMeasurementAsync(MeasurementReceived measurement, CancellationToken cancellationToken);
}
