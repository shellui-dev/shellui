using System.Text.RegularExpressions;
using Bunit;
using ShellUI.CLI.Services;
using ShellUI.Components;
using ShellUI.Templates;

namespace ShellUI.Tests;

public class PasswordInputTests : BunitContext
{
    [Fact]
    public void Input_IsHiddenAndTakesTheAttributes()
    {
        var password = Render<PasswordInput>(p => p.Add(c => c.Value, "secret").Add(c => c.Placeholder, "Password").Add(c => c.Class, "w-64")
            .AddUnmatched("id", "new").AddUnmatched("name", "Input.Password").AddUnmatched("autocomplete", "new-password"));

        var input = password.Find("input");
        Assert.Equal("password", input.GetAttribute("type"));
        Assert.Equal("secret", input.GetAttribute("value"));
        Assert.Equal("new", input.Id);
        Assert.Equal("Input.Password", input.GetAttribute("name"));
        Assert.Equal("new-password", input.GetAttribute("autocomplete"));
        Assert.Equal("false", input.GetAttribute("spellcheck"));
        Assert.Contains("w-64", password.Find("[data-shellui-password]").ClassList);

        Assert.Equal("current-password", Render<PasswordInput>().Find("input").GetAttribute("autocomplete"));
    }

    [Fact]
    public void Value_IsBound()
    {
        string? value = null;
        var password = Render<PasswordInput>(p => p.Add(c => c.ValueChanged, v => value = v));

        password.Find("input").Input("abc");

        Assert.Equal("abc", value);
    }

    [Fact]
    public void Toggle_IsANamedButtonThatDoesNotSubmit()
    {
        var button = Render<PasswordInput>().Find("button");

        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("Show password", button.GetAttribute("aria-label"));
        Assert.Equal("false", button.GetAttribute("aria-pressed"));
        Assert.False(button.HasAttribute("disabled"));
        Assert.True(Render<PasswordInput>(p => p.Add(c => c.Disabled, true)).Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void ShellUiJs_WithoutTheToggleCountsAsTooOld()
    {
        // The marker came with a later script, so a file that has it has the toggle too.
        Assert.Contains(ComponentInstaller.ShellUiJsMarker, ComponentRegistry.GetComponentContent("shellui-js"));
        Assert.Contains("[data-shellui-password-toggle]", ComponentRegistry.GetComponentContent("shellui-js"));
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void IdentityPages_KeepTheirFieldAndGetTheToggle(string newline)
    {
        var page = string.Join(newline,
            "    <InputText @bind-Value=\"Input.Email\" class=\"form-control\" />",
            "    <InputText type=\"password\" @bind-Value=\"Input.Password\" id=\"Input.Password\" class=\"form-control\" autocomplete=\"current-password\" />",
            "    <label for=\"Input.Password\">Password</label>");

        var restyled = AccountPages.Restyle(page);

        Assert.Single(Regex.Matches(restyled, "<PasswordToggle />"));
        Assert.Matches("<div class=\"relative\" data-shellui-password>\\s+<InputText type=\"password\" @bind-Value=\"Input.Password\" id=\"Input.Password\" class=\"pr-10 [^\"]*\" autocomplete=\"current-password\" />\\s+<PasswordToggle />\\s+</div>", restyled);
        Assert.Equal(newline == "\r\n", restyled.Contains("\r\n"));
    }
}
