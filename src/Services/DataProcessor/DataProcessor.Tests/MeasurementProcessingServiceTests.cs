using DataProcessor.Application.Abstractions.Repositories;
using DataProcessor.Application.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Shared.Contracts.Events;

namespace DataProcessor.Tests;

public class MeasurementProcessingServiceTests
{
    private readonly Mock<IMeterReadingRepository> _repository = new();
    private readonly Mock<ILogger<MeasurementProcessingService>> _logger = new();

    [Fact]
    public async Task ProcessAsync_Persists_Measurement()
    {
        var measurement = new MeasurementReceived(
            "meter-1",
            "Building A",
            "electricity",
            42.5,
            DateTimeOffset.UtcNow);

        var service = new MeasurementProcessingService(_repository.Object, _logger.Object);

        await service.ProcessAsync(measurement, """{"meterId":"meter-1"}""", CancellationToken.None);

        _repository.Verify(
            repository => repository.AddAsync(
                It.Is<Domain.Entities.MeterReading>(reading =>
                    reading.ExternalId == "meter-1"
                    && reading.Location == "Building A"
                    && reading.MeterType == "electricity"
                    && reading.Value == 42.5
                    && reading.RawPayload == """{"meterId":"meter-1"}"""),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
