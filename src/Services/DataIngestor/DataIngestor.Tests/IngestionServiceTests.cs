using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Application.Services;
using DataIngestor.Domain.Contracts.Models.WeakApp;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace DataIngestor.Tests;

public class IngestionServiceTests
{
    private readonly Mock<IWeakApiClient> _weakApiClient = new();
    private readonly Mock<IMessagePublisher> _messagePublisher = new();
    private readonly Mock<ILogger<IngestionService>> _logger = new();

    [Fact]
    public async Task IngestAsync_Publishes_Valid_Readings()
    {
        var readings = new List<MeterReadingModel>
        {
            new()
            {
                Id = "meter-1",
                Location = "Building A",
                Type = "electricity",
                Value = 42.5,
                RecordedAt = DateTimeOffset.UtcNow
            }
        };

        _weakApiClient
            .Setup(client => client.GetMeterReadingsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readings);

        var service = CreateService();
        var result = await service.IngestAsync(CancellationToken.None);

        result.FetchedCount.Should().Be(1);
        result.PublishedCount.Should().Be(1);
        result.SkippedCount.Should().Be(0);

        _messagePublisher.Verify(
            publisher => publisher.PublishMeasurementAsync(
                It.Is<MeasurementReceived>(measurement =>
                    measurement.MeterId == "meter-1"
                    && measurement.Location == "Building A"
                    && measurement.Type == "electricity"
                    && measurement.Value == 42.5),
                "reading.building.a",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task IngestAsync_Skips_Invalid_Readings()
    {
        var readings = new List<MeterReadingModel>
        {
            new()
            {
                Id = "",
                Location = "Building A",
                Type = "electricity",
                Value = 1,
                RecordedAt = DateTimeOffset.UtcNow
            }
        };

        _weakApiClient
            .Setup(client => client.GetMeterReadingsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readings);

        var service = CreateService();
        var result = await service.IngestAsync(CancellationToken.None);

        result.FetchedCount.Should().Be(1);
        result.PublishedCount.Should().Be(0);
        result.SkippedCount.Should().Be(1);

        _messagePublisher.Verify(
            publisher => publisher.PublishMeasurementAsync(
                It.IsAny<MeasurementReceived>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("Building A", "reading.building.a")]
    [InlineData("Floor/2", "reading.floor.2")]
    public void CreateRoutingKey_Normalizes_Location(string location, string expectedRoutingKey)
    {
        IngestionService.CreateRoutingKey(location).Should().Be(expectedRoutingKey);
    }

    private IngestionService CreateService() =>
        new(_weakApiClient.Object, _messagePublisher.Object, _logger.Object);
}
