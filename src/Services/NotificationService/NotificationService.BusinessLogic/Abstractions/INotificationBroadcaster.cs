using NotificationService.BusinessLogic.Models;

namespace NotificationService.BusinessLogic.Abstractions;

public interface INotificationBroadcaster
{
    Task BroadcastMeterReadingAsync(MeterReadingNotification notification, CancellationToken cancellationToken);
}
