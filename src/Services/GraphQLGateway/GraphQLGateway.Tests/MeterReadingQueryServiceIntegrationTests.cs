using GraphQLGateway.Application.Abstractions.Repositories;
using GraphQLGateway.Application.DTOs.MeterReadings;
using GraphQLGateway.Application.Services;
using FluentAssertions;
using Moq;

namespace GraphQLGateway.Tests;

public class MeterReadingQueryServiceTests
{
    private readonly Mock<IMeterReadingRepository> _repository = new();

    [Fact]
    public async Task GetMeterReadingsAsync_Uses_Normalized_Filter()
    {
        MeterReadingFilterDto? capturedFilter = null;

        _repository
            .Setup(repository => repository.SearchAsync(It.IsAny<MeterReadingFilterDto>(), It.IsAny<CancellationToken>()))
            .Callback<MeterReadingFilterDto, CancellationToken>((filter, _) => capturedFilter = filter)
            .ReturnsAsync(Array.Empty<MeterReadingDto>());

        var service = new MeterReadingQueryService(_repository.Object);

        await service.GetMeterReadingsAsync(
            new MeterReadingFilterDto { Skip = -1, Take = 500 },
            CancellationToken.None);

        capturedFilter.Should().NotBeNull();
        capturedFilter!.Skip.Should().Be(0);
        capturedFilter.Take.Should().Be(200);
    }
}
