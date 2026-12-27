using System.Runtime.CompilerServices;
using ShellUI.CLI.Services;
using ShellUI.Core.Models;

namespace ShellUI.Tests;

// `dotnet new blazorwasm`: no server, a wwwroot/index.html, and layouts in Layout.
public class WebAssemblyInitTests
{
    [Theory]
    [InlineData("wasm-net8")]
    [InlineData("wasm-net10")]
    public void IndexHtml_LoadsTheStylesheetAndScript(string template)
    {
        var html = InitService.RewriteWasmIndexHtml(Fixture(template, "index.html"));

        Assert.Contains("<link href=\"app.css\" rel=\"stylesheet\" />", html);
        Assert.DoesNotContain("bootstrap.min.css", html);
        var script = html.IndexOf("<script src=\"shellui.js\"></script>", StringComparison.Ordinal);
        Assert.InRange(script, 1, html.IndexOf("_framework/blazor.webassembly", StringComparison.Ordinal));
        Assert.Equal(html, InitService.RewriteWasmIndexHtml(html));
    }

    [Theory]
    [InlineData("wasm-net8")]
    [InlineData("wasm-net10")]
    public void TemplateStyles_ThatOverrideShellUIAreRemoved(string template)
    {
        var css = InitService.RemoveTemplateStyles(Fixture(template, "app.css"));

        Assert.DoesNotContain("Helvetica", css);
        Assert.DoesNotContain("#0071c1", css);
        Assert.DoesNotContain("btn", css);
        Assert.DoesNotContain(".form-", css);
        Assert.Contains("#blazor-error-ui {", css);
        Assert.Contains(".loading-progress {", css);
        Assert.Equal(css, InitService.RemoveTemplateStyles(css));

        const string own = "a, .btn-link {\n    color: hotpink;\n}\n";
        Assert.Equal(own, InitService.RemoveTemplateStyles(own));
    }

    [Theory]
    [InlineData("wasm-net8")]
    [InlineData("wasm-net10")]
    public void Menu_UsesTailwindsHiddenAndStillCountsAsUnedited(string template) => InApp(template, root =>
    {
        Assert.All(new[] { "MainLayout.razor", "MainLayout.razor.css", "NavMenu.razor", "NavMenu.razor.css" },
            f => Assert.True(DashboardSetup.IsStockContent(f, Fixture(template, f)), f));

        Assert.True(DashboardSetup.UseTailwindMenuClass(root));
        Assert.False(DashboardSetup.UseTailwindMenuClass(root));

        var menu = File.ReadAllText(Path.Combine(root, "Layout", "NavMenu.razor"));
        var css = File.ReadAllText(Path.Combine(root, "Layout", "NavMenu.razor.css"));
        Assert.Contains("collapseNavMenu ? \"hidden\" : null", menu);
        Assert.DoesNotContain("navbar-toggler-icon", menu);
        Assert.DoesNotContain(".collapse", css);
        Assert.True(DashboardSetup.IsStockContent("NavMenu.razor", menu));
        Assert.True(DashboardSetup.IsStockContent("NavMenu.razor.css", css));
    });

    [Fact]
    public void Dashboard_ReplacesEveryUseOfTheTemplateLayout()
    {
        const string layout = "Components.Layout.DashboardLayout02";

        var app = DashboardSetup.RewriteLayoutView(DashboardSetup.RewriteDefaultLayout(Fixture("wasm-net8", "App.razor"), layout), "MainLayout", layout);

        Assert.DoesNotContain("MainLayout", app);
        Assert.Contains($"<LayoutView Layout=\"@typeof({layout})\">", app);
    }

    [Fact]
    public void Project_IsDetectedAsWebAssembly() => InApp("wasm-net10", root =>
        Assert.Equal(ProjectType.BlazorWebAssembly, ProjectDetector.DetectProject(root).ProjectType));

    private static void InApp(string template, Action<string> test)
    {
        var root = Path.Combine(Path.GetTempPath(), "shellui-wasm-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "Layout"));
            File.WriteAllText(Path.Combine(root, "Shop.csproj"), "<Project Sdk=\"Microsoft.NET.Sdk.BlazorWebAssembly\"></Project>");
            File.WriteAllText(Path.Combine(root, "Program.cs"), "var builder = WebAssemblyHostBuilder.CreateDefault(args);");
            foreach (var file in new[] { "MainLayout.razor", "MainLayout.razor.css", "NavMenu.razor", "NavMenu.razor.css" })
                File.WriteAllText(Path.Combine(root, "Layout", file), Fixture(template, file));
            test(root);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    private static string Fixture(string template, string file, [CallerFilePath] string thisFile = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(thisFile)!, "Fixtures", "StockBlazor", template, file + ".txt"));
}
