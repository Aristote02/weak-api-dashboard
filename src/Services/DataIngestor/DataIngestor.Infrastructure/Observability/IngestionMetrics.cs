using DataIngestor.Application.DTOs.Ingestion;
using Prometheus;

namespace DataIngestor.Infrastructure.Observability;

public static class IngestionMetrics
{
    private static readonly Counter CyclesTotal = Metrics.CreateCounter(
        "weakapi_ingestion_cycles_total",
        "Total ingestion cycles completed successfully.");

    private static readonly Counter ErrorsTotal = Metrics.CreateCounter(
        "weakapi_ingestion_errors_total",
        "Total ingestion cycle failures.");

    private static readonly Counter ReadingsFetchedTotal = Metrics.CreateCounter(
        "weakapi_ingestion_readings_fetched_total",
        "Total meter readings fetched from WeakApp.");

    private static readonly Counter ReadingsPublishedTotal = Metrics.CreateCounter(
        "weakapi_ingestion_readings_published_total",
        "Total meter readings published to RabbitMQ.");

    private static readonly Counter ReadingsSkippedTotal = Metrics.CreateCounter(
        "weakapi_ingestion_readings_skipped_total",
        "Total meter readings skipped during ingestion.");

    private static readonly Gauge LastSuccessUnixTime = Metrics.CreateGauge(
        "weakapi_ingestion_last_success_timestamp",
        "Unix timestamp of the last successful ingestion cycle.");

    public static void RecordSuccess(IngestionResultDto result)
    {
        CyclesTotal.Inc();
        ReadingsFetchedTotal.Inc(result.FetchedCount);
        ReadingsPublishedTotal.Inc(result.PublishedCount);
        ReadingsSkippedTotal.Inc(result.SkippedCount);
        LastSuccessUnixTime.SetToCurrentTimeUtc();
    }

    public static void RecordError() => ErrorsTotal.Inc();
}
