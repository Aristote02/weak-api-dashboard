using System.Text.Json;
using DataIngestor.Domain.Contracts.Models.WeakApp;
using DataIngestor.Infrastructure.Clients.WeakApp;

namespace DataIngestor.Tests;

public class WeakAppMeterMapperTests
{
    [Fact]
    public void MapMany_Maps_Energy_Sensor()
    {
        var meters = new[]
        {
            new WeakAppMeterDto
            {
                Type = "energy",
                Name = "Office",
                Payload = JsonDocument.Parse("""{"energy":394.92}""").RootElement,
            },
        };

        var readings = WeakAppMeterMapper.MapMany(meters);

        readings.Should().ContainSingle();
        readings[0].Id.Should().Be("energy:office");
        readings[0].Location.Should().Be("Office");
        readings[0].Type.Should().Be("electricity");
        readings[0].Value.Should().Be(394.92);
    }

    [Fact]
    public void MapMany_Maps_AirQuality_Sensor()
    {
        var meters = new[]
        {
            new WeakAppMeterDto
            {
                Type = "air_quality",
                Name = "Corridor",
                Payload = JsonDocument.Parse("""{"co2":639,"pm25":48,"humidity":28}""").RootElement,
            },
        };

        var readings = WeakAppMeterMapper.MapMany(meters);

        readings.Should().ContainSingle();
        readings[0].Type.Should().Be("gas");
        readings[0].Value.Should().Be(639);
    }

    [Fact]
    public void MapMany_Maps_Motion_Sensor()
    {
        var meters = new[]
        {
            new WeakAppMeterDto
            {
                Type = "motion",
                Name = "Bedroom",
                Payload = JsonDocument.Parse("""{"motionDetected":true}""").RootElement,
            },
        };

        var readings = WeakAppMeterMapper.MapMany(meters);

        readings.Should().ContainSingle();
        readings[0].Type.Should().Be("heat");
        readings[0].Value.Should().Be(1);
    }
}
