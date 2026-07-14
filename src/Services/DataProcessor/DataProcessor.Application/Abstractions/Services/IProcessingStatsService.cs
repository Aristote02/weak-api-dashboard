using DataProcessor.Application.DTOs.Processing;

namespace DataProcessor.Application.Abstractions.Services;

public interface IProcessingStatsService
{
    Task<ProcessingStatsDto> GetStatsAsync(CancellationToken cancellationToken);
}
