using System.Xml.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using GraphQLGateway.Application;
using GraphQLGateway.Domain;
using GraphQLGateway.Infrastructure;
using FluentAssertions;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace GraphQLGateway.Tests;

public class ArchitectureTests
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Domain.AssemblyMarker).Assembly,
            typeof(Application.AssemblyMarker).Assembly,
            typeof(Infrastructure.AssemblyMarker).Assembly,
            typeof(GraphQLGateway.API.AssemblyMarker).Assembly)
        .Build();

    [Fact]
    public void Domain_Should_Not_Depend_On_Application()
    {
        Types().That().ResideInAssembly(typeof(Domain.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Application.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_Infrastructure()
    {
        Types().That().ResideInAssembly(typeof(Domain.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Infrastructure.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_Api()
    {
        Types().That().ResideInAssembly(typeof(Domain.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(GraphQLGateway.API.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Infrastructure()
    {
        Types().That().ResideInAssembly(typeof(Application.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Infrastructure.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Api()
    {
        Types().That().ResideInAssembly(typeof(Application.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(GraphQLGateway.API.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Infrastructure_Should_Not_Depend_On_Api()
    {
        Types().That().ResideInAssembly(typeof(Infrastructure.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(GraphQLGateway.API.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Theory]
    [InlineData("GraphQLGateway.Domain", new string[0])]
    [InlineData("GraphQLGateway.Application", new[] { "GraphQLGateway.Domain" })]
    [InlineData("GraphQLGateway.Infrastructure", new[] { "GraphQLGateway.Application", "GraphQLGateway.Domain" })]
    [InlineData("GraphQLGateway.API", new[] { "GraphQLGateway.Application", "GraphQLGateway.Infrastructure" })]
    public void Project_Should_Have_Expected_References(string projectName, string[] expectedReferences)
    {
        var references = GetProjectReferences(projectName);
        references.Should().BeEquivalentTo(expectedReferences.OrderBy(reference => reference));
    }

    private static string[] GetProjectReferences(string projectName)
    {
        var projectFile = Path.GetFullPath(
            Path.Combine(ServiceRoot, projectName, $"{projectName}.csproj"));
        var doc = XDocument.Load(projectFile);

        return doc.Descendants()
            .Where(element => element.Name.LocalName == "ProjectReference")
            .Select(element => element.Attribute("Include")?.Value)
            .Where(value => value is not null)
            .Select(value => Path.GetFileName(Path.GetDirectoryName(value!.Replace('\\', '/'))!))
            .OrderBy(value => value)
            .ToArray()!;
    }

    private static string ServiceRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
}
