namespace DataIngestor.Domain.Options;

public sealed record WeakApiOptions : IDataIngestorOptions
{
    public static string SectionName => "WeakApi";

    public required string BaseUrl { get; init; }

    public required string ApiKey { get; init; }
}
