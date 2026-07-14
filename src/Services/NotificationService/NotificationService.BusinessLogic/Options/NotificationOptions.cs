namespace NotificationService.BusinessLogic.Options;

public sealed record NotificationOptions : INotificationServiceOptions
{
    public static string SectionName => "Notification";

    public bool Enabled { get; init; } = true;

    public ushort PrefetchCount { get; init; } = 10;
}
