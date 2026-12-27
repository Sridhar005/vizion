using System.Xml.Linq;

namespace VizionIQ.SharedKernel.UnitTests.Architecture;

public sealed class ArchitectureTests
{
    private static readonly string Root = FindRepositoryRoot();

    [Theory]
    [InlineData(
        "src/Shared/VizionIQ.SharedKernel/VizionIQ.SharedKernel.csproj",
        new string[] { })]
    [InlineData(
        "src/Services/Platform/VizionIQ.Platform.Domain/VizionIQ.Platform.Domain.csproj",
        new[] { "VizionIQ.SharedKernel" })]
    [InlineData(
        "src/Services/Platform/VizionIQ.Platform.Application/VizionIQ.Platform.Application.csproj",
        new[] { "VizionIQ.Platform.Domain", "VizionIQ.SharedKernel" })]
    public void Project_ShouldReferenceOnlyAllowedProjects(
        string projectPath,
        string[] allowedReferences)
    {
        var fullPath = Path.Combine(
            Root,
            projectPath.Replace('/', Path.DirectorySeparatorChar));

        var document = XDocument.Load(fullPath);

        var references = document
            .Descendants("ProjectReference")
            .Select(x => Path.GetFileNameWithoutExtension(
                x.Attribute("Include")?.Value ?? string.Empty))
            .ToArray();

        foreach (var reference in references)
        {
            Assert.Contains(reference, allowedReferences);
        }
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(
                Path.Combine(directory.FullName, "VizionIQ.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "VizionIQ repository root not found.");
    }
}