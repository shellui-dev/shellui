using System.Text.RegularExpressions;
using ShellUI.Core.Models;
using ShellUI.Templates;
using Spectre.Console;

namespace ShellUI.CLI.Services;

// The blocks that are whole pages: settings-01, crud-01, not-found-01 and error-01.
public static class PageSetup
{
    private static readonly Regex LayoutLine = new(@"^[ \t]*@layout[ \t]+[\w.:]+", RegexOptions.Compiled | RegexOptions.Multiline);
    private static readonly Regex PageLine = new(@"^@page ""([^""]+)"".*?(\r?\n)", RegexOptions.Compiled);

    internal static string PagesFolder(string root)
    {
        var pages = Path.Combine(root, "Components", "Pages");
        var webAssembly = Path.Combine(root, "Pages");
        return !Directory.Exists(pages) && Directory.Exists(webAssembly) ? webAssembly : pages;
    }

    internal static bool IsWebAssembly(ProjectInfo project) =>
        File.Exists(project.ProjectPath) && File.ReadAllText(project.ProjectPath).Contains("Microsoft.NET.Sdk.BlazorWebAssembly", StringComparison.Ordinal);

    // The Router shows its NotFoundPage without the default layout, so that page names one.
    internal static string KeepLayout(string current, string content)
    {
        var layout = LayoutLine.Match(current);
        var page = PageLine.Match(content);
        return layout.Success && page.Success && !LayoutLine.IsMatch(content)
            ? content.Insert(page.Length, layout.Value.Trim() + page.Groups[2].Value)
            : content;
    }

    public static void Wire(IEnumerable<string> components, ShellUIConfig config)
    {
        var cwd = Directory.GetCurrentDirectory();
        foreach (var name in components)
        {
            if (ComponentRegistry.GetMetadata(name) is not { IsPageBlock: true } metadata) continue;

            var route = PageLine.Match(ComponentRegistry.GetComponentContent(name)!).Groups[1].Value;
            if (DashboardSetup.IsNavigableRoute(route))
            {
                AnsiConsole.MarkupLine($"[green]✓[/] Your page is at [cyan]{route}[/]. It shows sample data until you connect your own.");
                LinkInSidebar(cwd, config, Path.GetFileNameWithoutExtension(metadata.FilePath), route);
            }
            else if (name == "not-found-01" && !IsNotFoundPageUsed(cwd))
            {
                AnsiConsole.MarkupLine(File.Exists(Path.Combine(cwd, "Components", "App.razor"))
                    ? "[yellow]![/] To show it for unknown addresses, add this to Program.cs before app.UseAntiforgery(): app.UseStatusCodePagesWithReExecute(\"/not-found\");"
                    : "[yellow]![/] To show it for unknown addresses, put <NotFound /> from your Pages folder in the Router's NotFound section in App.razor.");
            }
        }
    }

    private static void LinkInSidebar(string cwd, ShellUIConfig config, string title, string route)
    {
        var sidebar = Path.Combine(cwd, config.ComponentsPath, "AppSidebar.razor");
        if (!File.Exists(sidebar)) return;
        var linked = DashboardSetup.AddSidebarLink(File.ReadAllText(sidebar), new DashboardSetup.PageLink(title, route, "page"));
        if (linked == null) return;
        File.WriteAllText(sidebar, linked);
        AnsiConsole.MarkupLine($"[green]✓[/] AppSidebar.razor: link to {title}");
    }

    // .NET 10 templates set the Router's NotFoundPage and call UseStatusCodePagesWithReExecute.
    private static bool IsNotFoundPageUsed(string cwd)
    {
        var program = Path.Combine(cwd, "Program.cs");
        if (File.Exists(program) && File.ReadAllText(program).Contains("UseStatusCodePages", StringComparison.Ordinal)) return true;
        return DashboardSetup.FindRoutesFile(cwd) is { } routes && File.ReadAllText(routes).Contains("NotFoundPage", StringComparison.Ordinal);
    }
}
