namespace GraphQLGateway.Application.DTOs.MeterReadings;

public sealed record MeterReadingDto
{
    public required Guid Id { get; init; }

    public required string Location { get; init; }

    public required string Type { get; init; }

    public required double Value { get; init; }

    public required DateTimeOffset RecordedAt { get; init; }

    public required DateTimeOffset IngestedAt { get; init; }
}
