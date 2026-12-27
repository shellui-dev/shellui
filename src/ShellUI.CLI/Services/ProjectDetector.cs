using ShellUI.Core.Models;
using System.Xml.Linq;

namespace ShellUI.CLI.Services;

public class ProjectDetector
{
    public static ProjectInfo DetectProject() => DetectProject(Directory.GetCurrentDirectory());

    public static ProjectInfo DetectProject(string directory)
    {
        var csprojFiles = Directory.GetFiles(directory, "*.csproj");
        
        if (csprojFiles.Length == 0)
        {
            throw new Exception("No .csproj file found in current directory. Please run this command from your Blazor project root.");
        }

        var csprojPath = csprojFiles[0];
        var projectName = Path.GetFileNameWithoutExtension(csprojPath);
        
        var doc = XDocument.Load(csprojPath);
        var sdk = doc.Root?.Attribute("Sdk")?.Value ?? "";
        
        var projectType = DetectProjectType(doc, csprojPath);
        var rootNamespace = DetectRootNamespace(doc, projectName);

        return new ProjectInfo
        {
            ProjectPath = csprojPath,
            ProjectName = projectName,
            RootNamespace = rootNamespace,
            ProjectType = projectType
        };
    }

    private static ProjectType DetectProjectType(XDocument doc, string csprojPath)
    {
        var projectDir = Path.GetDirectoryName(csprojPath) ?? "";
        
        var programCsPath = Path.Combine(projectDir, "Program.cs");
        if (File.Exists(programCsPath))
        {
            var programContent = File.ReadAllText(programCsPath);
            
            if (programContent.Contains("AddInteractiveServerComponents"))
                return ProjectType.BlazorServer;
            
            if (programContent.Contains("AddInteractiveWebAssemblyComponents"))
                return ProjectType.BlazorWebAssembly;
            
            if (programContent.Contains("AddRazorComponents"))
                return ProjectType.BlazorServerSideRendering;
        }

        var sdk = doc.Root?.Attribute("Sdk")?.Value ?? "";
        if (sdk.Contains("BlazorWebAssembly"))
            return ProjectType.BlazorWebAssembly;

        if (sdk.Contains("Web"))
            return ProjectType.BlazorServerSideRendering;

        return ProjectType.Unknown;
    }

    private static string DetectRootNamespace(XDocument doc, string projectName)
    {
        var rootNamespace = doc.Root?
            .Descendants("RootNamespace")
            .FirstOrDefault()?.Value;

        return SanitizeNamespace(string.IsNullOrWhiteSpace(rootNamespace) ? projectName : rootNamespace);
    }

    // The .NET 8/9 templates write e.g. <RootNamespace>my-app</RootNamespace>; the compiler and Razor use my_app.
    internal static string SanitizeNamespace(string value) =>
        string.Join(".", value.Trim().Split('.', StringSplitOptions.RemoveEmptyEntries).Select(segment =>
        {
            var identifier = new string(segment.Select(c => char.IsLetterOrDigit(c) || c == '_' ? c : '_').ToArray());
            return char.IsDigit(identifier[0]) ? "_" + identifier : identifier;
        }));
}

public class ProjectInfo
{
    public required string ProjectPath { get; set; }
    public required string ProjectName { get; set; }
    public required string RootNamespace { get; set; }
    public ProjectType ProjectType { get; set; }
}

