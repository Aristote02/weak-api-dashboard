using Microsoft.Extensions.DependencyInjection;
using NotificationService.BusinessLogic.Abstractions.Services;
using NotificationService.BusinessLogic.Messaging;
using NotificationService.BusinessLogic.Services;

namespace NotificationService.BusinessLogic.DI;

public static class BusinessLogicDependencies
{
    public static IServiceCollection ConfigureBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<INotificationProcessingService, NotificationProcessingService>();
        services.AddHostedService<MeasurementNotificationConsumerWorker>();

        return services;
    }
}
