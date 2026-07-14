using DataIngestor.Domain.Contracts.Models.WeakApp;

namespace DataIngestor.Application.Abstractions.Services;

public interface IWeakApiClient
{
    Task<IReadOnlyList<MeterReadingModel>> GetMeterReadingsAsync(CancellationToken cancellationToken);
}
