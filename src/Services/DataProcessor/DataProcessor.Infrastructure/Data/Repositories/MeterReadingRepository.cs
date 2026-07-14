using DataProcessor.Application.Abstractions.Repositories;
using DataProcessor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataProcessor.Infrastructure.Data.Repositories;

public sealed class MeterReadingRepository : IMeterReadingRepository
{
    private readonly ProcessorDbContext _dbContext;

    public MeterReadingRepository(ProcessorDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(MeterReading reading, CancellationToken cancellationToken)
    {
        await _dbContext.MeterReadings.AddAsync(reading, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        _dbContext.MeterReadings.CountAsync(cancellationToken);
}
