using DataIngestor.Application.Abstractions.Services;
using DataIngestor.Application.DTOs.Ingestion;
using FastEndpoints;

namespace DataIngestor.Api.Features.Ingestion.TriggerIngestion;

public sealed class TriggerIngestionEndpoint : EndpointWithoutRequest<IngestionResultDto>
{
    private readonly IIngestionService _ingestionService;

    public TriggerIngestionEndpoint(IIngestionService ingestionService)
    {
        _ingestionService = ingestionService;
    }

    public override void Configure()
    {
        Post("/api/ingestion/trigger");
        AllowAnonymous();
        Summary(summary =>
        {
            summary.Summary = "Fetch meter readings from WeakApp and publish them to RabbitMQ.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await _ingestionService.IngestAsync(ct);
        await Send.OkAsync(result, ct);
    }
}
