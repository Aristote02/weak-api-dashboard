using GraphQLGateway.API.Configuration;
using GraphQLGateway.API.Extensions;
using GraphQLGateway.API.GraphQL;
using GraphQLGateway.Application.DI;
using GraphQLGateway.Domain.Options;
using GraphQLGateway.Infrastructure;
using GraphQLGateway.Infrastructure.Data;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddOptionsWithBaseValidationOnStart<ConnectionStringsOptions>(
    configuration,
    options => options.Postgres);

services.AddHealthChecks()
    .AddDbContextCheck<GatewayDbContext>();

services.AddProblemDetails();
services.AddExceptionHandler<GlobalExceptionHandler>();
services.AddInfrastructure(configuration);
services.ConfigureApplication();

services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .ModifyRequestOptions(options =>
    {
        options.IncludeExceptionDetails = builder.Environment.IsDevelopment();
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpMetrics();
app.UseExceptionHandler();
app.UseCors("AllowFrontend");
app.MapGraphQL("/graphql").RequireCors("AllowFrontend");
app.MapHealthChecks("/health");
app.MapMetrics();

app.Run();

public partial class Program;
