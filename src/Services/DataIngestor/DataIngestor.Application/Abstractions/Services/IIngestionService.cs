using DataIngestor.Application.DTOs.Ingestion;

namespace DataIngestor.Application.Abstractions.Services;

public interface IIngestionService
{
    Task<IngestionResultDto> IngestAsync(CancellationToken cancellationToken);
}
