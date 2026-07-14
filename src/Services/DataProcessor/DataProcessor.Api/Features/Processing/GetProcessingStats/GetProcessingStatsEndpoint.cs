using DataProcessor.Application.Abstractions.Services;
using DataProcessor.Application.DTOs.Processing;
using FastEndpoints;

namespace DataProcessor.Api.Features.Processing.GetProcessingStats;

public sealed class GetProcessingStatsEndpoint : EndpointWithoutRequest<ProcessingStatsDto>
{
    private readonly IProcessingStatsService _processingStatsService;

    public GetProcessingStatsEndpoint(IProcessingStatsService processingStatsService)
    {
        _processingStatsService = processingStatsService;
    }

    public override void Configure()
    {
        Get("/api/processing/stats");
        AllowAnonymous();
        Summary(summary =>
        {
            summary.Summary = "Returns the total number of persisted meter readings.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var stats = await _processingStatsService.GetStatsAsync(ct);
        await Send.OkAsync(stats, ct);
    }
}
