using DataProcessor.Api.Configuration;
using DataProcessor.Api.Extensions;
using DataProcessor.Application.DI;
using DataProcessor.Domain.Options;
using DataProcessor.Infrastructure;
using DataProcessor.Infrastructure.Data;
using FastEndpoints;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddOptionsWithBaseValidationOnStart<ConnectionStringsOptions>(configuration, options => options.Postgres, options => options.RabbitMq);
services.AddOptionsWithBaseValidationOnStart<ProcessingOptions>(configuration);

services.Configure<HostOptions>(options =>
{
    options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});

services.AddHealthChecks()
    .AddDbContextCheck<ProcessorDbContext>();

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