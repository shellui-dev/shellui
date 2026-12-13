using System;
using System.IO;
using System.Reflection;

namespace ShellUI.Core.Models;

public class ComponentMetadata
{
    public required string Name { get; set; }
    public required string DisplayName { get; set; }
    public required string Description { get; set; }
    public required ComponentCategory Category { get; set; }
    public List<string> Dependencies { get; set; } = new();

    // NuGet packages the component needs; the CLI runs `dotnet add package` for each.
    public List<NuGetDependency> NuGetDependencies { get; set; } = new();

    // Relative to Components/UI (LayoutPath for a layout block, the pages folder for a page block)
    public required string FilePath { get; set; }

    // When true, file is written to LayoutPath instead of ComponentsPath.
    public bool IsLayoutBlock { get; set; }

    // A whole page, written to Components/Pages (Pages in a standalone WebAssembly app).
    public bool IsPageBlock { get; set; }

    public bool IsBlock => IsLayoutBlock || IsPageBlock;

    public bool IsAvailable { get; set; } = true;

    public string Version => GetCurrentVersion();

    public List<string> Variants { get; set; } = new();
    public List<string> Tags { get; set; } = new();

    private static string GetCurrentVersion()
    {
        try
        {
            var currentDir = AppDomain.CurrentDomain.BaseDirectory;
            var dir = new DirectoryInfo(currentDir);

            while (dir != null)
            {
                var propsFile = Path.Combine(dir.FullName, "Directory.Build.props");
                if (File.Exists(propsFile))
                {
                    var content = File.ReadAllText(propsFile);
                    var match = System.Text.RegularExpressions.Regex.Match(content, @"<ShellUIVersion>([^<]+)</ShellUIVersion>");
                    if (match.Success)
                    {
                        var version = match.Groups[1].Value.Trim();
                        var suffixMatch = System.Text.RegularExpressions.Regex.Match(content, @"<ShellUIVersionSuffix>([^<]*)</ShellUIVersionSuffix>");
                        if (suffixMatch.Success && !string.IsNullOrEmpty(suffixMatch.Groups[1].Value.Trim()))
                        {
                            version += "-" + suffixMatch.Groups[1].Value.Trim();
                        }
                        return version;
                    }
                }
                dir = dir.Parent;
            }
        }
        catch
        {
        }

        // Fallback: the assembly version set from Directory.Build.props
        var assembly = typeof(ComponentMetadata).Assembly;
        var assemblyVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
        if (assemblyVersion != null)
            return assemblyVersion.InformationalVersion.Split('+')[0];

        return "0.4.0";
    }
}

