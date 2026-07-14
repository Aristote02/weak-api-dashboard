namespace DataIngestor.Domain.Options;

public sealed record ConnectionStringsOptions : IDataIngestorOptions
{
    public static string SectionName => "ConnectionStrings";

    public required string RabbitMq { get; init; }
}
