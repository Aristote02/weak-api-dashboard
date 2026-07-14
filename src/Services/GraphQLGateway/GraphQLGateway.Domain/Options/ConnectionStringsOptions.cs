namespace GraphQLGateway.Domain.Options;

public sealed record ConnectionStringsOptions : IGraphQLGatewayOptions
{
    public static string SectionName => "ConnectionStrings";

    public required string Postgres { get; init; }
}
