using GraphQLGateway.Application.DTOs.MeterReadings;
using GraphQLGateway.Domain.Enums;

namespace GraphQLGateway.Application.Abstractions.Repositories;

public interface IMeterReadingRepository
{
    Task<IReadOnlyList<MeterReadingDto>> SearchAsync(MeterReadingFilterDto filter, CancellationToken cancellationToken);

    Task<IReadOnlyList<MeterReadingAggregationDto>> GetAggregationsAsync(
        MeterReadingGroupBy groupBy,
        string? location,
        string? type,
        CancellationToken cancellationToken);
}
