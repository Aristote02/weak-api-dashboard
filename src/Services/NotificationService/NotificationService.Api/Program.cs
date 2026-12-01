using NotificationService.Api.Configuration;
using NotificationService.Api.Extensions;
using NotificationService.Api.Hubs;
using NotificationService.Api.Services;
using NotificationService.BusinessLogic.Abstractions;
using NotificationService.BusinessLogic.DI;
using NotificationService.BusinessLogic.Options;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddOptionsWithBaseValidationOnStart<ConnectionStringsOptions>(
    configuration,
    options => options.RabbitMq);
services.AddOptionsWithBaseValidationOnStart<NotificationOptions>(configuration);

services.Configure<HostOptions>(options =>
{
    options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});

services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

services.AddHealthChecks();
services.AddProblemDetails();
services.AddExceptionHandler<GlobalExceptionHandler>();
services.AddSignalR();
services.AddSingleton<INotificationBroadcaster, SignalRNotificationBroadcaster>();
services.ConfigureBusinessLogic();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpMetrics();
app.UseCors("AllowFrontend");
app.UseExceptionHandler();
app.MapHub<NotificationHub>(NotificationHub.HubPath).RequireCors("AllowFrontend");
app.MapHealthChecks("/health");
app.MapMetrics();

app.Run();

public partial class Program;
