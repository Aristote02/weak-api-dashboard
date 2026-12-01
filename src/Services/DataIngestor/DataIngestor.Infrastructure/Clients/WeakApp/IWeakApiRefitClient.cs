using DataIngestor.Domain.Contracts.Models.WeakApp;
using Refit;

namespace DataIngestor.Infrastructure.Clients.WeakApp;

public interface IWeakApiRefitClient
{
    [Get("/meters")]
    Task<IReadOnlyList<WeakAppMeterDto>> GetMetersAsync(CancellationToken cancellationToken = default);
}
