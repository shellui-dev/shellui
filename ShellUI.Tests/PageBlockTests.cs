using ShellUI.CLI.Services;
using ShellUI.Core.Models;
using ShellUI.Templates;

namespace ShellUI.Tests;

public class PageBlockTests : IDisposable
{
    private const string StockNotFound = "@page \"/not-found\"\n@layout MainLayout\n\n<h3>Not Found</h3>\n<p>Sorry, the content you are looking for does not exist.</p>";
    private readonly string _root = Directory.CreateTempSubdirectory("shellui-pages").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    public static TheoryData<string, string, string> Blocks => new()
    {
        { "settings-01", "Settings.razor", "/settings" },
        { "crud-01", "Customers.razor", "/customers" },
        { "not-found-01", "NotFound.razor", "/not-found" },
        { "error-01", "Error.razor", "/Error" }
    };

    [Theory]
    [MemberData(nameof(Blocks))]
    public void EveryPageBlock_StartsWithItsRoute(string name, string file, string route)
    {
        var metadata = ComponentRegistry.GetMetadata(name)!;

        Assert.True(metadata.IsAvailable);
        Assert.True(metadata.IsPageBlock);
        Assert.Equal(file, metadata.FilePath);
        Assert.StartsWith($"@page \"{route}\"", ComponentRegistry.GetComponentContent(name));
    }

    [Theory]
    [InlineData("Components/Pages", "Components/Pages")]
    [InlineData("Pages", "Pages")]
    [InlineData("wwwroot", "Components/Pages")]
    public void PageBlocks_GoToTheAppsPagesFolder(string existing, string expected)
    {
        Directory.CreateDirectory(Path.Combine(_root, existing));

        var path = ComponentInstaller.InstalledFilePath(ComponentRegistry.GetMetadata("settings-01")!, new ShellUIConfig(), _root);

        Assert.Equal(Path.GetFullPath(Path.Combine(_root, expected, "Settings.razor")), path);
    }

    [Fact]
    public void IsUnedited_AcceptsTheStockPageAsInitAndADashboardLeaveIt()
    {
        var restyled = StockPages.Restyle("NotFound.razor", StockNotFound);
        var onDashboard = DashboardSetup.RetargetLayoutDirective(restyled, "MainLayout", "DashboardLayout02");

        Assert.NotEqual(StockNotFound, restyled);
        Assert.True(StockPages.IsUnedited("NotFound.razor", StockNotFound));
        Assert.True(StockPages.IsUnedited("NotFound.razor", restyled));
        Assert.True(StockPages.IsUnedited("NotFound.razor", onDashboard));
        Assert.True(StockPages.IsUnedited("NotFound.razor", onDashboard.Replace("\n", "\r\n")));
    }

    [Fact]
    public void IsUnedited_RejectsYourOwnPage()
    {
        Assert.False(StockPages.IsUnedited("NotFound.razor", StockNotFound.Replace("Sorry", "Oops")));
        Assert.False(StockPages.IsUnedited("Settings.razor", StockNotFound));
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void KeepLayout_CarriesTheLayoutOver(string newline)
    {
        var block = ComponentRegistry.GetComponentContent("not-found-01")!.Replace("\r\n", "\n").Replace("\n", newline);

        var page = PageSetup.KeepLayout(StockNotFound, block);

        Assert.StartsWith($"@page \"/not-found\"{newline}@layout MainLayout{newline}", page);
        Assert.Equal(page, PageSetup.KeepLayout(StockNotFound, page));
        Assert.Equal(block, PageSetup.KeepLayout("@page \"/not-found\"", block));
    }

    [Theory]
    [InlineData("new(\"Home\", \"/\", \"home\"),")]
    [InlineData("new(\"Home\", \"/\", \"home\")")]
    public void AddSidebarLink_AddsItOnceAfterTheOthers(string links)
    {
        var sidebar = $"private static readonly NavLink[] Links =\n    [\n        {links}\n    ];";
        var link = new DashboardSetup.PageLink("Settings", "/settings", "page");

        var linked = DashboardSetup.AddSidebarLink(sidebar, link)!;

        Assert.Contains("new(\"Home\", \"/\", \"home\"),\n        new(\"Settings\", \"/settings\", \"page\"),\n    ];", linked);
        Assert.Null(DashboardSetup.AddSidebarLink(linked, link));
        Assert.Null(DashboardSetup.AddSidebarLink("<Sidebar />", link));
    }
}
