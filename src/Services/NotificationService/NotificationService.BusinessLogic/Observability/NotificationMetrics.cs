using Prometheus;

namespace NotificationService.BusinessLogic.Observability;

public static class NotificationMetrics
{
    private static readonly Counter NotificationsSentTotal = Metrics.CreateCounter(
        "weakapi_notification_messages_sent_total",
        "Total measurement notifications broadcast via SignalR.");

    private static readonly Counter NotificationErrorsTotal = Metrics.CreateCounter(
        "weakapi_notification_errors_total",
        "Total notification processing failures.");

    public static void RecordSent() => NotificationsSentTotal.Inc();

    public static void RecordError() => NotificationErrorsTotal.Inc();
}
