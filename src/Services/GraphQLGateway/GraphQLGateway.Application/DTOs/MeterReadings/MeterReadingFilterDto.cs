namespace GraphQLGateway.Application.DTOs.MeterReadings;

public sealed record MeterReadingFilterDto
{
    public string? Location { get; init; }

    public string? Type { get; init; }

    public DateTimeOffset? RecordedFrom { get; init; }

    public DateTimeOffset? RecordedTo { get; init; }

    public int Skip { get; init; }

    public int Take { get; init; } = 50;
}
