using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Domain.Contracts.Models.WeakApp;

namespace DataIngestor.Infrastructure.Clients.WeakApp;

public sealed class WeakApiClient(IWeakApiRefitClient refitClient) : IWeakApiClient
{
    public async Task<IReadOnlyList<MeterReadingModel>> GetMeterReadingsAsync(CancellationToken cancellationToken)
    {
        var readings = await refitClient.GetMetersAsync(cancellationToken);
        return readings ?? Array.Empty<MeterReadingModel>();
    }
}
