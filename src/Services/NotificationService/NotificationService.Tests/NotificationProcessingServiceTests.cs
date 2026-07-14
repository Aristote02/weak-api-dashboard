using Moq;
using NotificationService.BusinessLogic.Abstractions;
using NotificationService.BusinessLogic.Models;
using NotificationService.BusinessLogic.Services;
using Shared.Contracts.Events;

namespace NotificationService.Tests;

public class NotificationProcessingServiceTests
{
    private readonly Mock<INotificationBroadcaster> _broadcaster = new();

    [Fact]
    public async Task ProcessMeasurementAsync_Broadcasts_Meter_Reading()
    {
        var measurement = new MeasurementReceived(
            "meter-1",
            "Building A",
            "electricity",
            42.5,
            DateTimeOffset.UtcNow);

        var service = new NotificationProcessingService(_broadcaster.Object, Mock.Of<Microsoft.Extensions.Logging.ILogger<NotificationProcessingService>>());

        await service.ProcessMeasurementAsync(measurement, CancellationToken.None);

        _broadcaster.Verify(
            broadcaster => broadcaster.BroadcastMeterReadingAsync(
                It.Is<MeterReadingNotification>(notification =>
                    notification.Id == "meter-1"
                    && notification.Location == "Building A"
                    && notification.Type == "electricity"
                    && notification.Value == 42.5),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
