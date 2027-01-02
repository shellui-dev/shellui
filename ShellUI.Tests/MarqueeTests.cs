using Bunit;
using ShellUI.Components;

namespace ShellUI.Tests;

public class MarqueeTests : BunitContext
{
    [Fact]
    public void Content_IsRepeatedButReadOnce()
    {
        var copies = Render<Marquee>(p => p.Add(c => c.Repeat, 3).AddChildContent("<a href='/'>Logo</a>")).FindAll(".shrink-0");

        Assert.Equal(3, copies.Count);
        Assert.All(copies, c => Assert.Equal("Logo", c.TextContent.Trim()));
        Assert.Null(copies[0].GetAttribute("aria-hidden"));
        Assert.False(copies[0].HasAttribute("data-marquee-copy"));
        Assert.All(copies.Skip(1), c =>
        {
            Assert.Equal("true", c.GetAttribute("aria-hidden"));
            Assert.True(c.HasAttribute("data-marquee-copy"));
            Assert.Contains("motion-reduce:hidden", c.ClassList);
        });
    }

    [Fact]
    public void Content_IsShownAtLeastOnce() =>
        Assert.Single(Render<Marquee>(p => p.Add(c => c.Repeat, 0)).FindAll(".shrink-0"));

    [Theory]
    [InlineData(false, "flex-row", "shellui-marquee-x", "mask-x-from-85%")]
    [InlineData(true, "flex-col", "shellui-marquee-y", "mask-y-from-85%")]
    public void Vertical_TurnsTheRowIntoAColumn(bool vertical, string direction, string animation, string mask)
    {
        var marquee = Render<Marquee>(p => p.Add(c => c.Vertical, vertical));
        var root = marquee.Find(".overflow-hidden");

        Assert.Contains(direction, root.ClassList);
        Assert.Contains(mask, root.ClassList);
        Assert.Contains(root.Children[0].ClassList, c => c.StartsWith("motion-safe:animate-[" + animation));
    }

    [Fact]
    public void Options_ChangeTheAnimation()
    {
        var root = Render<Marquee>(p => p.Add(c => c.Reverse, true).Add(c => c.PauseOnHover, false).Add(c => c.Fade, false)
            .Add(c => c.Duration, 20).Add(c => c.Gap, "3rem").Add(c => c.Class, "h-40")).Find(".overflow-hidden");

        Assert.Equal("--marquee-gap: 3rem; --marquee-duration: 20s", root.GetAttribute("style"));
        Assert.Contains("h-40", root.ClassList);
        Assert.DoesNotContain(root.ClassList, c => c.StartsWith("mask-"));
        Assert.Equal("animation-direction: reverse", root.Children[0].GetAttribute("style"));
        Assert.DoesNotContain(root.Children[0].ClassList, c => c.Contains("paused"));
    }
}
