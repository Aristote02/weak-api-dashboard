namespace DataProcessor.Domain.Options;

public sealed record ProcessingOptions : IDataProcessorOptions
{
    public static string SectionName => "Processing";

    public bool Enabled { get; init; } = true;

    public ushort PrefetchCount { get; init; } = 10;
}
