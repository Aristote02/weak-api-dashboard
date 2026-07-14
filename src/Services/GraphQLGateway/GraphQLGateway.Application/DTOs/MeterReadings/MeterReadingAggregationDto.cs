namespace GraphQLGateway.Application.DTOs.MeterReadings;

public sealed record MeterReadingAggregationDto
{
    public required string Key { get; init; }

    public required int Count { get; init; }

    public required double Average { get; init; }

    public required double Min { get; init; }

    public required double Max { get; init; }
}
