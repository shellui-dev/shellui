using Bunit;
using Microsoft.AspNetCore.Components;
using ShellUI.CLI.Services;
using ShellUI.Components;
using ShellUI.Templates;

namespace ShellUI.Tests;

// shellui.js runs these components on pages without interactivity, from the attributes they render.
public class StaticPagesTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    [Fact]
    public void ShellUiJs_HandlesEveryAttributeTheComponentsRender()
    {
        var js = ComponentRegistry.GetComponentContent("shellui-js")!;

        foreach (var attribute in new[] { "data-shellui-theme-toggle", "data-shellui-copy", "data-shellui-otp", "data-shellui-sidebar", "data-otp-slot", "data-toggled-style", "data-collapsible-mode" })
            Assert.Contains($"[{attribute}]", js);
    }

    // Adding or updating a component replaces an older shellui.js, which wouldn't handle the attributes.
    [Fact]
    public void ShellUiJs_HasTheMarkerTheInstallerLooksFor()
    {
        Assert.Contains(ComponentInstaller.ShellUiJsMarker, ComponentRegistry.GetComponentContent("shellui-js")!);
    }

    [Fact]
    public void ThemeToggle_RendersBothIconsForCssToChoose()
    {
        var button = _ctx.Render<ThemeToggle>().Find("button");

        Assert.True(button.HasAttribute("data-shellui-theme-toggle"));
        Assert.Contains("dark:block", button.Children[0].ClassName);
        Assert.Contains("dark:hidden", button.Children[1].ClassName);
    }

    [Fact]
    public void CopyButton_CarriesTheTextAndIsDisabledWithoutOne()
    {
        Assert.Equal("npm i", _ctx.Render<CopyButton>(p => p.Add(c => c.Text, "npm i")).Find("button").GetAttribute("data-shellui-copy"));
        Assert.True(_ctx.Render<CopyButton>().Find("button").HasAttribute("disabled"));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void CopyButton_RaisesOnCopiedOnlyWhenTheBrowserCopied(bool copied, int expected)
    {
        var raised = 0;
        _ctx.JSInterop.Setup<bool>("ShellUI.copied", _ => true).SetResult(copied);
        var button = _ctx.Render<CopyButton>(p => p.Add(c => c.Text, "npm i").Add(c => c.OnCopied, EventCallback.Factory.Create(this, () => { raised++; })));

        button.Find("button").Click();

        Assert.Equal(expected, raised);
    }

    [Theory]
    [InlineData(SidebarCollapsible.Offcanvas)]
    [InlineData(SidebarCollapsible.Icon)]
    public void Sidebar_CarriesTheStyleOfItsOtherState(SidebarCollapsible mode)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        string[] Styles(bool open, string attribute) => _ctx.Render<SidebarProvider>(p => p
                .Add(c => c.DefaultOpen, open)
                .AddChildContent<Sidebar>(s => s.Add(c => c.Collapsible, mode)))
            .FindAll("[data-toggled-style]").Select(e => e.GetAttribute(attribute)!).ToArray();

        Assert.Equal(2, Styles(true, "style").Length);
        Assert.Equal(Styles(false, "style"), Styles(true, "data-toggled-style"));
        Assert.Equal(Styles(true, "style"), Styles(false, "data-toggled-style"));
    }
}
