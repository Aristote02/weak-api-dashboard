using GraphQLGateway.Application.Abstractions.Repositories;
using GraphQLGateway.Application.DTOs.MeterReadings;
using GraphQLGateway.Domain.Enums;
using GraphQLGateway.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GraphQLGateway.Infrastructure.Data.Repositories;

public sealed class MeterReadingRepository : IMeterReadingRepository
{
    private readonly GatewayDbContext _dbContext;

    public MeterReadingRepository(GatewayDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<MeterReadingDto>> SearchAsync(MeterReadingFilterDto filter, CancellationToken cancellationToken)
    {
        var query = ApplyFilters(_dbContext.MeterReadings.AsNoTracking(), filter);

        var readings = await query
            .OrderByDescending(reading => reading.RecordedAt)
            .Skip(filter.Skip)
            .Take(filter.Take)
            .Select(reading => new MeterReadingDto
            {
                Id = reading.Id,
                Location = reading.Location,
                Type = reading.MeterType,
                Value = reading.Value,
                RecordedAt = reading.RecordedAt,
                IngestedAt = reading.IngestedAt
            })
            .ToListAsync(cancellationToken);

        return readings;
    }

    public async Task<IReadOnlyList<MeterReadingAggregationDto>> GetAggregationsAsync(
        MeterReadingGroupBy groupBy,
        string? location,
        string? type,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.MeterReadings.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(reading => reading.Location == location);
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(reading => reading.MeterType == type);
        }

        var aggregations = groupBy switch
        {
            MeterReadingGroupBy.Location => await query
                .GroupBy(reading => reading.Location)
                .Select(group => new MeterReadingAggregationDto
                {
                    Key = group.Key,
                    Count = group.Count(),
                    Average = group.Average(reading => reading.Value),
                    Min = group.Min(reading => reading.Value),
                    Max = group.Max(reading => reading.Value)
                })
                .OrderBy(result => result.Key)
                .ToListAsync(cancellationToken),
            MeterReadingGroupBy.Type => await query
                .GroupBy(reading => reading.MeterType)
                .Select(group => new MeterReadingAggregationDto
                {
                    Key = group.Key,
                    Count = group.Count(),
                    Average = group.Average(reading => reading.Value),
                    Min = group.Min(reading => reading.Value),
                    Max = group.Max(reading => reading.Value)
                })
                .OrderBy(result => result.Key)
                .ToListAsync(cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(groupBy), groupBy, "Unsupported group-by value.")
        };

        return aggregations;
    }

    private static IQueryable<Domain.Entities.MeterReading> ApplyFilters(
        IQueryable<Domain.Entities.MeterReading> query,
        MeterReadingFilterDto filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            query = query.Where(reading => reading.Location == filter.Location);
        }

        if (!string.IsNullOrWhiteSpace(filter.Type))
        {
            query = query.Where(reading => reading.MeterType == filter.Type);
        }

        if (filter.RecordedFrom.HasValue)
        {
            query = query.Where(reading => reading.RecordedAt >= filter.RecordedFrom.Value);
        }

        if (filter.RecordedTo.HasValue)
        {
            query = query.Where(reading => reading.RecordedAt <= filter.RecordedTo.Value);
        }

        return query;
    }
}
