namespace Shared.Contracts.Events;

/// <summary>
/// Published when a real-time notification should be pushed to clients.
/// </summary>
public record NotificationCreated(
    string EventType,
    string Payload,
    DateTimeOffset CreatedAt);
