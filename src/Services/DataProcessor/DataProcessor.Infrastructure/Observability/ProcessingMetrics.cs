using Prometheus;

namespace DataProcessor.Infrastructure.Observability;

public static class ProcessingMetrics
{
    private static readonly Counter MessagesProcessedTotal = Metrics.CreateCounter(
        "weakapi_processor_messages_processed_total",
        "Total measurement messages persisted to Postgres.");

    private static readonly Counter ProcessingErrorsTotal = Metrics.CreateCounter(
        "weakapi_processor_errors_total",
        "Total measurement processing failures.");

    public static void RecordProcessed() => MessagesProcessedTotal.Inc();

    public static void RecordError() => ProcessingErrorsTotal.Inc();
}
