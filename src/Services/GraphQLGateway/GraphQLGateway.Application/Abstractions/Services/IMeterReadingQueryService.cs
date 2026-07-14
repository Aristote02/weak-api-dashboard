using GraphQLGateway.Application.Abstractions.Repositories;
using GraphQLGateway.Application.DTOs.MeterReadings;
using GraphQLGateway.Domain.Enums;

namespace GraphQLGateway.Application.Abstractions.Services;

public interface IMeterReadingQueryService
{
    Task<IReadOnlyList<MeterReadingDto>> GetMeterReadingsAsync(
        MeterReadingFilterDto filter,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MeterReadingAggregationDto>> GetAggregationsAsync(
        MeterReadingGroupBy groupBy,
        string? location,
        string? type,
        CancellationToken cancellationToken);
}
