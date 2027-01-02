using System.Globalization;
using Bunit;
using ShellUI.CLI.Services;
using ShellUI.Components;
using ShellUI.Templates;

namespace ShellUI.Tests;

public class NumberTickerTests : BunitContext
{
    private static void InCulture(string name, Action test)
    {
        var before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(name);
        try { test(); }
        finally { CultureInfo.CurrentCulture = before; }
    }

    [Theory]
    [InlineData("en-US", "12,345.60")]
    [InlineData("de-DE", "12.345,60")]
    public void Number_IsRenderedFinishedInTheAppsCulture(string culture, string expected) => InCulture(culture, () =>
    {
        var ticker = Render<NumberTicker>(p => p.Add(c => c.Value, 12345.6m).Add(c => c.From, 0.5m).Add(c => c.DecimalPlaces, 2)).Find("[data-shellui-motion=count]");

        Assert.Equal("12345.6", ticker.GetAttribute("data-value"));
        Assert.Equal("0.5", ticker.GetAttribute("data-from"));
        Assert.Equal(culture, ticker.GetAttribute("data-culture"));
        Assert.Equal(2, ticker.ChildNodes.Length);
        Assert.Equal(expected, ticker.Children[0].TextContent);
        Assert.Equal(expected, ticker.Children[1].TextContent);
    });

    [Fact]
    public void ScreenReaders_GetOnlyTheFinishedNumber()
    {
        var ticker = Render<NumberTicker>(p => p.Add(c => c.Value, 5)).Find("[data-shellui-motion]");

        Assert.Contains("sr-only", ticker.Children[0].ClassList);
        Assert.Equal("true", ticker.Children[1].GetAttribute("aria-hidden"));
    }

    [Fact]
    public void StatCard_TakesOneAsItsValue()
    {
        var card = Render<StatCard>(p => p.Add(c => c.Title, "Users").Add<NumberTicker>(c => c.ValueContent!, n => n.Add(c => c.Value, 1200)));

        Assert.NotNull(card.Find("p.text-2xl [data-shellui-motion=count]"));
        Assert.Equal("42", Render<StatCard>(p => p.Add(c => c.Value, "42")).Find("p.text-2xl").TextContent);
    }

    [Fact]
    public void Script_IsInstalledWithIt()
    {
        Assert.Contains("shellui-js", ComponentRegistry.GetMetadata("number-ticker")!.Dependencies);
        Assert.Contains(ComponentInstaller.ShellUiJsMarker, ComponentRegistry.GetComponentContent("shellui-js"));
    }
}
