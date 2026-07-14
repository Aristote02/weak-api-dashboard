namespace Shared.Contracts.Events;

/// <summary>
/// Published when a meter measurement is received from the unstable API.
/// </summary>
public record MeasurementReceived(
    string MeterId,
    string Location,
    string Type,
    double Value,
    DateTimeOffset RecordedAt);
