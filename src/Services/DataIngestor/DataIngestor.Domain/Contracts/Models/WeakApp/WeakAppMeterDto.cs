using System.Text.Json;

namespace DataIngestor.Domain.Contracts.Models.WeakApp;

/// <summary>
/// Raw item returned by WeakApp <c>GET /meters</c>.
/// Shape: { "type": "energy", "name": "Office", "payload": { ... } }
/// </summary>
public sealed record WeakAppMeterDto
{
    public required string Type { get; init; }

    public required string Name { get; init; }

    public JsonElement Payload { get; init; }
}
