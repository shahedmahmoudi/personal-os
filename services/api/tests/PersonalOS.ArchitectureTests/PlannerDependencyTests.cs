using System.Xml.Linq;

namespace PersonalOS.ArchitectureTests;

public sealed class PlannerDependencyTests
{
    [Theory]
    [InlineData("Domain", "")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application")]
    [InlineData("Presentation", "Application")]
    public void ProjectShouldOnlyReferenceAllowedLayers(
        string layer,
        string allowedLayers)
    {
        var root = FindSolutionDirectory();

        var projectName = $"PersonalOS.Planner.{layer}";

        var projectPath = Path.Combine(
            root,
            "src",
            "Modules",
            "Planner",
            projectName,
            $"{projectName}.csproj");

        var document = XDocument.Load(projectPath);

        var references = document
            .Descendants("ProjectReference")
            .Select(element => (string?)element.Attribute("Include"))
            .OfType<string>()
            .Select(path => Path.GetFileNameWithoutExtension(
                path.Replace('\\', '/')))
            .ToArray();

        var allowed = allowedLayers
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => $"PersonalOS.Planner.{name}")
            .ToArray();

        Assert.All(references, reference =>
            Assert.Contains(reference, allowed));
    }

    private static string FindSolutionDirectory()
    {
        var directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(
                directory.FullName, "PersonalOS.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "PersonalOS solution directory not found.");
    }
}