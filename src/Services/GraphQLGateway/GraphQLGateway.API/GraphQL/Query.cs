using GraphQLGateway.Application.Abstractions.Services;
using GraphQLGateway.Application.DTOs.MeterReadings;
using GraphQLGateway.Domain.Enums;
using HotChocolate;

namespace GraphQLGateway.API.GraphQL;

public sealed class Query
{
    public Task<IReadOnlyList<MeterReadingDto>> GetMeterReadings(
        [Service] IMeterReadingQueryService queryService,
        string? location,
        string? type,
        DateTimeOffset? recordedFrom,
        DateTimeOffset? recordedTo,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        var filter = new MeterReadingFilterDto
        {
            Location = location,
            Type = type,
            RecordedFrom = recordedFrom,
            RecordedTo = recordedTo,
            Skip = skip,
            Take = take
        };

        return queryService.GetMeterReadingsAsync(filter, cancellationToken);
    }

    public Task<IReadOnlyList<MeterReadingAggregationDto>> GetMeterReadingAggregations(
        [Service] IMeterReadingQueryService queryService,
        MeterReadingGroupBy groupBy,
        string? location,
        string? type,
        CancellationToken cancellationToken = default) =>
        queryService.GetAggregationsAsync(groupBy, location, type, cancellationToken);
}
