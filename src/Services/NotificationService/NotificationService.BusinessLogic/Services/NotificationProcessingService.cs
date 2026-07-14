using NotificationService.BusinessLogic.Abstractions;
using NotificationService.BusinessLogic.Abstractions.Services;
using NotificationService.BusinessLogic.Models;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace NotificationService.BusinessLogic.Services;

public sealed class NotificationProcessingService : INotificationProcessingService
{
    private readonly INotificationBroadcaster _notificationBroadcaster;
    private readonly ILogger<NotificationProcessingService> _logger;

    public NotificationProcessingService(
        INotificationBroadcaster notificationBroadcaster,
        ILogger<NotificationProcessingService> logger)
    {
        _notificationBroadcaster = notificationBroadcaster;
        _logger = logger;
    }

    public async Task ProcessMeasurementAsync(MeasurementReceived measurement, CancellationToken cancellationToken)
    {
        var notification = new MeterReadingNotification
        {
            Id = measurement.MeterId,
            Location = measurement.Location,
            Type = measurement.Type,
            Value = measurement.Value,
            RecordedAt = measurement.RecordedAt
        };

        await _notificationBroadcaster.BroadcastMeterReadingAsync(notification, cancellationToken);

        _logger.LogInformation(
            "Broadcast meter reading notification for {MeterId} at {Location}.",
            measurement.MeterId,
            measurement.Location);
    }
}
