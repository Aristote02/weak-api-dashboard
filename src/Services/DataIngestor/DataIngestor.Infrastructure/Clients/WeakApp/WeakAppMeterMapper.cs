using System.Text.Json;
using DataIngestor.Domain.Contracts.Models.WeakApp;

namespace DataIngestor.Infrastructure.Clients.WeakApp;

public static class WeakAppMeterMapper
{
    public static IReadOnlyList<MeterReadingModel> MapMany(IEnumerable<WeakAppMeterDto> meters)
    {
        var readings = new List<MeterReadingModel>();

        foreach (var meter in meters)
        {
            if (TryMap(meter, out var reading))
            {
                readings.Add(reading);
            }
        }

        return readings;
    }

    internal static bool TryMap(WeakAppMeterDto meter, out MeterReadingModel reading)
    {
        reading = default!;

        var location = meter.Name?.Trim();
        var sensorType = meter.Type?.Trim();

        if (string.IsNullOrWhiteSpace(location) || string.IsNullOrWhiteSpace(sensorType))
        {
            return false;
        }

        if (!TryExtractValue(sensorType, meter.Payload, out var value))
        {
            return false;
        }

        reading = new MeterReadingModel
        {
            Id = $"{sensorType}:{location}".ToLowerInvariant(),
            Location = location,
            Type = MapMeterType(sensorType),
            Value = value,
            RecordedAt = DateTimeOffset.UtcNow,
        };

        return true;
    }

    internal static string MapMeterType(string sensorType) =>
        sensorType.Trim().ToLowerInvariant() switch
        {
            "energy" => "electricity",
            "air_quality" => "gas",
            "motion" => "heat",
            "water" => "water",
            _ => sensorType.Trim().ToLowerInvariant(),
        };

    private static bool TryExtractValue(string sensorType, JsonElement payload, out double value)
    {
        value = 0;

        if (payload.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
        {
            return false;
        }

        return sensorType.Trim().ToLowerInvariant() switch
        {
            "energy" => TryGetNumber(payload, "energy", out value),
            "air_quality" => TryGetNumber(payload, "co2", out value)
                || TryGetNumber(payload, "pm25", out value)
                || TryGetNumber(payload, "humidity", out value),
            "motion" => TryGetBoolean(payload, "motionDetected", out var detected)
                ? AssignBoolean(detected, out value)
                : false,
            "water" => TryGetNumber(payload, "water", out value)
                || TryGetNumber(payload, "flow", out value)
                || TryGetFirstNumber(payload, out value),
            _ => TryGetFirstNumber(payload, out value),
        };
    }

    private static bool AssignBoolean(bool detected, out double value)
    {
        value = detected ? 1d : 0d;
        return true;
    }

    private static bool TryGetNumber(JsonElement payload, string propertyName, out double value)
    {
        value = 0;

        if (!payload.TryGetProperty(propertyName, out var property))
        {
            return false;
        }

        if (property.ValueKind == JsonValueKind.Number && property.TryGetDouble(out value))
        {
            return true;
        }

        return property.ValueKind == JsonValueKind.String
            && double.TryParse(property.GetString(), out value);
    }

    private static bool TryGetBoolean(JsonElement payload, string propertyName, out bool value)
    {
        value = false;

        if (!payload.TryGetProperty(propertyName, out var property))
        {
            return false;
        }

        if (property.ValueKind == JsonValueKind.True || property.ValueKind == JsonValueKind.False)
        {
            value = property.GetBoolean();
            return true;
        }

        return property.ValueKind == JsonValueKind.String
            && bool.TryParse(property.GetString(), out value);
    }

    private static bool TryGetFirstNumber(JsonElement payload, out double value)
    {
        value = 0;

        if (payload.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        foreach (var property in payload.EnumerateObject())
        {
            if (TryGetNumber(payload, property.Name, out value))
            {
                return true;
            }
        }

        return false;
    }
}
