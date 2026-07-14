using System.Xml.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace DataProcessor.Tests;

public class ArchitectureTests
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Domain.AssemblyMarker).Assembly,
            typeof(Application.AssemblyMarker).Assembly,
            typeof(Infrastructure.AssemblyMarker).Assembly,
            typeof(Api.AssemblyMarker).Assembly)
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
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Api.AssemblyMarker).Assembly))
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
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Api.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Infrastructure_Should_Not_Depend_On_Api()
    {
        Types().That().ResideInAssembly(typeof(Infrastructure.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Api.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Theory]
    [InlineData("DataProcessor.Domain", new string[0])]
    [InlineData("DataProcessor.Application", new[] { "DataProcessor.Domain", "Shared.Contracts" })]
    [InlineData("DataProcessor.Infrastructure", new[] { "DataProcessor.Application", "DataProcessor.Domain", "Shared.Contracts" })]
    [InlineData("DataProcessor.Api", new[] { "DataProcessor.Application", "DataProcessor.Infrastructure" })]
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
            .Select(value => Path.GetFileNameWithoutExtension(value!.Replace('\\', '/')))
            .OrderBy(value => value)
            .ToArray()!;
    }

    private static string ServiceRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
}
