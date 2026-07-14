using GraphQLGateway.API.Configuration;
using GraphQLGateway.API.Extensions;
using GraphQLGateway.API.GraphQL;
using GraphQLGateway.Application.DI;
using GraphQLGateway.Domain.Options;
using GraphQLGateway.Infrastructure;
using GraphQLGateway.Infrastructure.Data;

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

app.UseExceptionHandler();
app.MapGraphQL("/graphql");
app.MapHealthChecks("/health");

app.Run();

public partial class Program;
