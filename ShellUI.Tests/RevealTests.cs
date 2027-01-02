using Bunit;
using ShellUI.CLI.Services;
using ShellUI.Components;
using ShellUI.Templates;

namespace ShellUI.Tests;

public class RevealTests : BunitContext
{
    [Fact]
    public void Content_StartsHiddenOnlyUntilItIsVisible()
    {
        var reveal = Render<Reveal>(p => p.Add(c => c.Delay, 80).Add(c => c.Duration, 400).Add(c => c.Class, "w-64")
            .AddUnmatched("id", "hero").AddChildContent("<p>Hello</p>")).Find("[data-shellui-motion=reveal]");

        Assert.Equal("hero", reveal.Id);
        Assert.Equal("Hello", reveal.TextContent.Trim());
        Assert.Equal("transition-duration: 400ms; transition-delay: 80ms", reveal.GetAttribute("style"));
        Assert.Contains("w-64", reveal.ClassList);
        Assert.Contains("motion-safe:not-data-visible:opacity-0", reveal.ClassList);
        Assert.DoesNotContain("opacity-0", reveal.ClassList);
    }

    [Fact]
    public void Content_ShowsWithoutScriptsAndInPrint()
    {
        var classes = RevealVariants.Get(blur: true).Split(' ');

        Assert.Contains("noscript:opacity-100!", classes);
        Assert.Contains("print:opacity-100!", classes);
        Assert.Contains("print:transition-none!", classes);
        Assert.Contains("noscript:blur-none!", classes);
        Assert.Contains("print:blur-none!", classes);
    }

    [Theory]
    [InlineData(RevealDirection.Up, "motion-safe:not-data-visible:translate-y-6")]
    [InlineData(RevealDirection.Down, "motion-safe:not-data-visible:-translate-y-6")]
    [InlineData(RevealDirection.Left, "motion-safe:not-data-visible:translate-x-6")]
    [InlineData(RevealDirection.Right, "motion-safe:not-data-visible:-translate-x-6")]
    [InlineData(RevealDirection.None, null)]
    public void Direction_SetsWhereTheContentComesFrom(RevealDirection direction, string? expected)
    {
        var moves = RevealVariants.Get(direction).Split(' ').Where(c => c.Contains("translate-"));

        Assert.Equal(expected is null ? [] : new[] { expected }, moves);
    }

    [Fact]
    public void Motion_IsOffForPeopleWhoAskForLess()
    {
        var hiding = RevealVariants.Get(RevealDirection.Left, blur: true).Split(' ').Where(c => c.Contains("not-data-visible"));

        Assert.All(hiding, c => Assert.StartsWith("motion-safe:", c));
    }

    [Fact]
    public void Script_IsInstalledWithIt()
    {
        Assert.Contains("shellui-js", ComponentRegistry.GetMetadata("reveal")!.Dependencies);
        Assert.Contains(ComponentInstaller.ShellUiJsMarker, ComponentRegistry.GetComponentContent("shellui-js"));
    }
}
