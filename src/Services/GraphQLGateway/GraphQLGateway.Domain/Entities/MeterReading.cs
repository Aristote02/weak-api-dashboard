namespace GraphQLGateway.Domain.Entities;

public sealed class MeterReading
{
    public Guid Id { get; set; }

    public string? ExternalId { get; set; }

    public required string Location { get; set; }

    public required string MeterType { get; set; }

    public double Value { get; set; }

    public string? Unit { get; set; }

    public DateTimeOffset RecordedAt { get; set; }

    public DateTimeOffset IngestedAt { get; set; }

    public string? RawPayload { get; set; }
}
