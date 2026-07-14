namespace DataIngestor.Domain.Contracts.Models.WeakApp;

/// <summary>
/// Shape returned by the unstable WeakApp <c>GET /meters</c> endpoint.
/// </summary>
public sealed record MeterReadingModel
{
    public required string Id { get; init; }

    public required string Location { get; init; }

    public required string Type { get; init; }

    public required double Value { get; init; }

    public required DateTimeOffset RecordedAt { get; init; }
}
