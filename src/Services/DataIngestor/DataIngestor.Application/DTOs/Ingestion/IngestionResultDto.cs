namespace DataIngestor.Application.DTOs.Ingestion;

public sealed record IngestionResultDto
{
    public required int FetchedCount { get; init; }

    public required int PublishedCount { get; init; }

    public required int SkippedCount { get; init; }

    public required DateTimeOffset CompletedAt { get; init; }
}
