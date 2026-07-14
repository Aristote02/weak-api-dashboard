using System.Xml.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace NotificationService.Tests;

public class ArchitectureTests
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(BusinessLogic.AssemblyMarker).Assembly,
            typeof(Api.AssemblyMarker).Assembly)
        .Build();

    [Fact]
    public void BusinessLogic_Should_Not_Depend_On_Api()
    {
        Types().That().ResideInAssembly(typeof(BusinessLogic.AssemblyMarker).Assembly)
            .Should().NotDependOnAny(Types().That().ResideInAssembly(typeof(Api.AssemblyMarker).Assembly))
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Theory]
    [InlineData("NotificationService.BusinessLogic", new[] { "Shared.Contracts" })]
    [InlineData("NotificationService.Api", new[] { "NotificationService.BusinessLogic" })]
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
