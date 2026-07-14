using GraphQLGateway.Application.Abstractions.Repositories;
using GraphQLGateway.Application.Abstractions.Services;
using GraphQLGateway.Application.DTOs.MeterReadings;
using GraphQLGateway.Domain.Enums;

namespace GraphQLGateway.Application.Services;

public sealed class MeterReadingQueryService : IMeterReadingQueryService
{
    private const int MaxPageSize = 200;

    private readonly IMeterReadingRepository _meterReadingRepository;

    public MeterReadingQueryService(IMeterReadingRepository meterReadingRepository)
    {
        _meterReadingRepository = meterReadingRepository;
    }

    public Task<IReadOnlyList<MeterReadingDto>> GetMeterReadingsAsync(
        MeterReadingFilterDto filter,
        CancellationToken cancellationToken)
    {
        var normalizedFilter = filter with
        {
            Skip = Math.Max(0, filter.Skip),
            Take = Math.Clamp(filter.Take, 1, MaxPageSize)
        };

        return _meterReadingRepository.SearchAsync(normalizedFilter, cancellationToken);
    }

    public Task<IReadOnlyList<MeterReadingAggregationDto>> GetAggregationsAsync(
        MeterReadingGroupBy groupBy,
        string? location,
        string? type,
        CancellationToken cancellationToken) =>
        _meterReadingRepository.GetAggregationsAsync(groupBy, location, type, cancellationToken);
}
