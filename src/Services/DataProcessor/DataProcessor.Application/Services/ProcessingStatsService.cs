using DataProcessor.Application.Abstractions.Repositories;
using DataProcessor.Application.Abstractions.Services;
using DataProcessor.Application.DTOs.Processing;

namespace DataProcessor.Application.Services;

public sealed class ProcessingStatsService : IProcessingStatsService
{
    private readonly IMeterReadingRepository _meterReadingRepository;

    public ProcessingStatsService(IMeterReadingRepository meterReadingRepository)
    {
        _meterReadingRepository = meterReadingRepository;
    }

    public async Task<ProcessingStatsDto> GetStatsAsync(CancellationToken cancellationToken)
    {
        var totalReadings = await _meterReadingRepository.CountAsync(cancellationToken);

        return new ProcessingStatsDto
        {
            TotalReadings = totalReadings
        };
    }
}
