using DataProcessor.Domain.Entities;

namespace DataProcessor.Application.Abstractions.Repositories;

public interface IMeterReadingRepository
{
    Task AddAsync(MeterReading reading, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);
}
