namespace DataIngestor.Domain.Options;

public sealed record IngestionOptions : IDataIngestorOptions
{
    public static string SectionName => "Ingestion";

    public bool Enabled { get; init; } = true;

    public int PollingIntervalSeconds { get; init; } = 30;
}
