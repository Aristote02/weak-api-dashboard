using Microsoft.AspNetCore.SignalR;

namespace NotificationService.Api.Hubs;

public sealed class NotificationHub : Hub
{
    public const string HubPath = "/hubs/notifications";
}
