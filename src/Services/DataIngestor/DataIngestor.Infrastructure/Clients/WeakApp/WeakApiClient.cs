using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Domain.Contracts.Models.WeakApp;

namespace DataIngestor.Infrastructure.Clients.WeakApp;

public sealed class WeakApiClient(IWeakApiRefitClient refitClient) : IWeakApiClient
{
    public async Task<IReadOnlyList<MeterReadingModel>> GetMeterReadingsAsync(CancellationToken cancellationToken)
    {
        var meters = await refitClient.GetMetersAsync(cancellationToken);
        return meters is null ? Array.Empty<MeterReadingModel>() : WeakAppMeterMapper.MapMany(meters);
    }
}
