namespace DataProcessor.Domain.Options;

public sealed record ConnectionStringsOptions : IDataProcessorOptions
{
    public static string SectionName => "ConnectionStrings";

    public required string Postgres { get; init; }

    public required string RabbitMq { get; init; }
}
