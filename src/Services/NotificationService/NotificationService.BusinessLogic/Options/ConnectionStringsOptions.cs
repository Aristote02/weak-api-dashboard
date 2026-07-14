namespace NotificationService.BusinessLogic.Options;

public sealed record ConnectionStringsOptions : INotificationServiceOptions
{
    public static string SectionName => "ConnectionStrings";

    public required string RabbitMq { get; init; }
}
