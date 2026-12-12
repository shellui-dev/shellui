using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using ShellUI.Components;
using ShellUI.Templates;

namespace ShellUI.Tests;

public class MaskedInputTests : IDisposable
{
    private readonly BunitContext _ctx = new();
    private readonly List<string> _values = new();

    public void Dispose() => _ctx.Dispose();

    private IRenderedComponent<MaskedInput> Render(string mask, string? value = null, bool unmasked = false) =>
        _ctx.Render<MaskedInput>(p => p
            .Add(c => c.Mask, mask)
            .Add(c => c.Value, value)
            .Add(c => c.Unmasked, unmasked)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<string>(this, _values.Add)));

    private static string? Text(IRenderedComponent<MaskedInput> input) => input.Find("input").GetAttribute("value");

    [Theory]
    [InlineData("##/##/####", "12122026", "12/12/2026")]
    [InlineData("##/##/####", "12", "12")]
    [InlineData("##/##/####", "12/", "12/")]
    [InlineData("##/##/####", "121", "12/1")]
    [InlineData("##/##/####", "12-12-2026", "12/12/2026")]
    [InlineData("##/##/####", "12/12/20269", "12/12/2026")]
    [InlineData("(###) ###-####", "5551234567", "(555) 123-4567")]
    [InlineData("+27 ## ### ####", "821234567", "+27 82 123 4567")]
    [InlineData("+27 ## ### ####", "+27821234567", "+27 82 123 4567")]
    [InlineData("+27 ## ### ####", "+2", "+2")]
    [InlineData("#### #### #### ####", "4242424242424242", "4242 4242 4242 4242")]
    [InlineData("aa-###", "1ab2", "ab-2")]
    [InlineData("**-**", "a1?b2", "a1-b2")]
    [InlineData("\\a-##", "12", "a-12")]
    [InlineData("## %", "12", "12 %")]
    [InlineData("##/##", "abc", "")]
    public void Typing_FormatsTheText(string mask, string typed, string expected)
    {
        var input = Render(mask);

        input.Find("input").Input(typed);

        Assert.Equal(expected, Text(input) ?? "");
        Assert.Equal(expected, _values.LastOrDefault() ?? "");
    }

    [Fact]
    public void Unmasked_GivesAndTakesOnlyTheTypedCharacters()
    {
        var input = Render("+27 ## ### ####", "271234567", unmasked: true);
        Assert.Equal("+27 27 123 4567", Text(input));

        input.Find("input").Input("+27 82 1");
        Assert.Equal("821", _values[^1]);
        Assert.Equal("+27 82 1", Text(input));
    }

    [Fact]
    public void Unmasked_KeepsATypedSeparatorWhenTheParentRenders()
    {
        var input = Render("##/##", "12", unmasked: true);
        input.Find("input").Input("12/");

        input.Render(p => p.Add(c => c.Value, "12"));

        Assert.Equal("12/", Text(input));
    }

    [Fact]
    public void ANewValueOrMask_IsFormatted()
    {
        var input = Render("##/##", "1234");
        Assert.Equal("12/34", Text(input));

        input.Render(p => p.Add(c => c.Value, "5678"));
        Assert.Equal("56/78", Text(input));

        input.Render(p => p.Add(c => c.Mask, "##-##"));
        Assert.Equal("56-78", Text(input));

        input.Render(p => p.Add(c => c.Value, null));
        Assert.Equal("", Text(input) ?? "");
    }

    [Fact]
    public void PlaceholderAndKeyboard_FollowTheMask()
    {
        Assert.Equal("(___) ___", Render("(###) ###").Find("input").GetAttribute("placeholder"));
        Assert.Equal("numeric", Render("(###) ###").Find("input").GetAttribute("inputmode"));
        Assert.Equal("text", Render("aa-##").Find("input").GetAttribute("inputmode"));
    }

    [Fact]
    public void BothCopiesOfShellUiJs_FormatTheSameWay()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "ShellUI.slnx"))) root = root.Parent;
        var package = File.ReadAllText(Path.Combine(root!.FullName, "src", "ShellUI.Components", "wwwroot", "shellui.js"));

        Assert.Equal(MaskBlock(package), MaskBlock(ComponentRegistry.GetComponentContent("shellui-js")!));
    }

    private static string MaskBlock(string js)
    {
        var match = Regex.Match(js.Replace("\r\n", "\n"), @"^// MaskedInput:.*?^\}$", RegexOptions.Singleline | RegexOptions.Multiline);
        Assert.True(match.Success);
        return match.Value;
    }
}
