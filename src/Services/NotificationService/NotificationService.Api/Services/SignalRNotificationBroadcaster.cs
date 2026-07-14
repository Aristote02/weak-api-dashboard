using Microsoft.AspNetCore.SignalR;
using NotificationService.Api.Hubs;
using NotificationService.BusinessLogic.Abstractions;
using NotificationService.BusinessLogic.Models;

namespace NotificationService.Api.Services;

public sealed class SignalRNotificationBroadcaster : INotificationBroadcaster
{
    public const string MeterReadingReceivedMethod = "meterReadingReceived";

    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationBroadcaster(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task BroadcastMeterReadingAsync(MeterReadingNotification notification, CancellationToken cancellationToken) =>
        _hubContext.Clients.All.SendAsync(MeterReadingReceivedMethod, notification, cancellationToken);
}
