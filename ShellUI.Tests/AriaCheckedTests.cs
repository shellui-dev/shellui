using Bunit;
using ShellUI.Components;

namespace ShellUI.Tests;

public class AriaCheckedTests
{
    [Theory]
    [InlineData(true, "true")]
    [InlineData(false, "false")]
    public void SwitchAndCheckbox_TellScreenReadersTheirState(bool on, string expected)
    {
        using var ctx = new BunitContext();

        Assert.Equal(expected, ctx.Render<Switch>(p => p.Add(c => c.Checked, on)).Find("button").GetAttribute("aria-checked"));
        Assert.Equal(expected, ctx.Render<Checkbox>(p => p.Add(c => c.Checked, on)).Find("[role=checkbox]").GetAttribute("aria-checked"));
    }

    [Fact]
    public void RadioGroupItem_TellsScreenReadersItsState()
    {
        using var ctx = new BunitContext();

        var group = ctx.Render<RadioGroup>(p => p.Add(c => c.Value, "a")
            .AddChildContent<RadioGroupItem>(i => i.Add(c => c.Value, "a"))
            .AddChildContent<RadioGroupItem>(i => i.Add(c => c.Value, "b")));

        Assert.Equal(new[] { "true", "false" }, group.FindAll("[role=radio]").Select(r => r.GetAttribute("aria-checked")));
    }
}
