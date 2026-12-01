using DataIngestor.Api.Configuration;
using DataIngestor.Api.Extensions;
using DataIngestor.Application.DI;
using DataIngestor.Domain.Options;
using DataIngestor.Infrastructure;
using FastEndpoints;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddOptionsWithBaseValidationOnStart<ConnectionStringsOptions>(configuration, options => options.RabbitMq);
services.AddOptionsWithBaseValidationOnStart<WeakApiOptions>(configuration, options => options.BaseUrl, options => options.ApiKey);
services.AddOptionsWithBaseValidationOnStart<IngestionOptions>(configuration);

services.Configure<HostOptions>(options =>
{
    options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});

services.AddHealthChecks();
services.AddProblemDetails();
services.AddExceptionHandler<GlobalExceptionHandler>();
services.AddFastEndpoints();
services.AddInfrastructure(configuration);
services.ConfigureApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpMetrics();
app.UseExceptionHandler();
app.UseFastEndpoints();
app.MapHealthChecks("/health");
app.MapMetrics();

app.Run();