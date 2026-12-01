namespace DataIngestor.Domain.Contracts.Models.WeakApp;

/// <summary>
/// Normalized meter reading used inside the ingestor after mapping WeakApp payloads.
/// </summary>
public sealed record MeterReadingModel
{
    public required string Id { get; init; }

    public required string Location { get; init; }

    public required string Type { get; init; }

    public required double Value { get; init; }

    public required DateTimeOffset RecordedAt { get; init; }
}
