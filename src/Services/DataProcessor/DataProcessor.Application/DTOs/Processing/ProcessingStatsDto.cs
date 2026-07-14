namespace DataProcessor.Application.DTOs.Processing;

public sealed record ProcessingStatsDto
{
    public required int TotalReadings { get; init; }
}
