namespace NotificationService.BusinessLogic.Models;

public sealed record MeterReadingNotification
{
    public required string Id { get; init; }

    public required string Location { get; init; }

    public required string Type { get; init; }

    public required double Value { get; init; }

    public required DateTimeOffset RecordedAt { get; init; }
}
